<template>
  <div class="home-container">
    <el-header class="header">
      <div class="logo">我的备忘录</div>
      <div class="user-info">
        <span>{{ username }}</span>
        <el-button link type="danger" @click="logout">退出</el-button>
      </div>
    </el-header>

    <el-main class="main-content">
      <el-card class="create-card">
        <el-input v-model="newMemo.title" placeholder="标题" class="mb-2" />
        <el-input v-model="newMemo.content" type="textarea" placeholder="内容" class="mb-2" />
        <el-button type="primary" @click="createMemo" :loading="creating" class="w-100">添加备忘录</el-button>
      </el-card>

      <div class="memo-list">
        <el-empty v-if="memos.length === 0" description="暂无备忘录" />
        <el-card v-for="memo in memos" :key="memo.id" class="memo-item" :class="{ completed: memo.isCompleted }">
          <template #header>
            <div class="memo-header">
              <span class="memo-title">{{ memo.title }}</span>
              <div>
                <el-checkbox v-model="memo.isCompleted" @change="updateMemo(memo)">完成</el-checkbox>
                <el-button type="danger" icon="Delete" circle size="small" @click="deleteMemo(memo.id)" />
              </div>
            </div>
          </template>
          <div class="memo-content">{{ memo.content }}</div>
          <div class="memo-date">{{ new Date(memo.createdAt).toLocaleString() }}</div>
        </el-card>
      </div>
    </el-main>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted } from 'vue';
import { useRouter } from 'vue-router';
import api from '../api';
import { ElMessage } from 'element-plus';

const router = useRouter();
const username = localStorage.getItem('username');
const memos = ref<any[]>([]);
const creating = ref(false);

const newMemo = reactive({
  title: '',
  content: ''
});

const fetchMemos = async () => {
  try {
    const res = await api.get('/memo');
    memos.value = res.data;
  } catch (e) {
    console.error(e);
  }
};

const createMemo = async () => {
  if (!newMemo.title) {
    ElMessage.warning('标题不能为空');
    return;
  }
  creating.value = true;
  try {
    await api.post('/memo', newMemo);
    newMemo.title = '';
    newMemo.content = '';
    await fetchMemos();
    ElMessage.success('备忘录已添加');
  } catch (e) {
    console.error(e);
  } finally {
    creating.value = false;
  }
};

const updateMemo = async (memo: any) => {
  try {
    await api.put(`/memo/${memo.id}`, {
      title: memo.title,
      content: memo.content,
      isCompleted: memo.isCompleted
    });
  } catch (e) {
    console.error(e);
    // 发生错误时回滚状态
    memo.isCompleted = !memo.isCompleted;
  }
};

const deleteMemo = async (id: number) => {
  try {
    await api.delete(`/memo/${id}`);
    memos.value = memos.value.filter(m => m.id !== id);
    ElMessage.success('备忘录已删除');
  } catch (e) {
    console.error(e);
  }
};

const logout = () => {
  localStorage.removeItem('token');
  localStorage.removeItem('username');
  router.push('/login');
};

onMounted(fetchMemos);
</script>

<style scoped>
.home-container {
  max-width: 800px;
  margin: 0 auto;
  min-height: 100vh;
  background-color: #fff;
}

.header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  border-bottom: 1px solid #eee;
  padding: 0 20px;
  background-color: #fff;
  position: sticky;
  top: 0;
  z-index: 10;
}

.logo {
  font-weight: bold;
  font-size: 1.2rem;
  color: #409eff;
}

.main-content {
  padding: 20px;
}

.create-card {
  margin-bottom: 20px;
}

.mb-2 {
  margin-bottom: 10px;
}

.w-100 {
  width: 100%;
}

.memo-item {
  margin-bottom: 15px;
  transition: all 0.3s;
}

.memo-item.completed .memo-title {
  text-decoration: line-through;
  color: #999;
}

.memo-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.memo-title {
  font-weight: bold;
}

.memo-date {
  font-size: 0.8rem;
  color: #999;
  margin-top: 10px;
  text-align: right;
}
</style>
