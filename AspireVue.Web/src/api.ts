import axios from 'axios';
import { ElMessage } from 'element-plus';

const api = axios.create({
    baseURL: '/api', // 代理会处理剩余部分
    timeout: 10000
});

// 请求拦截器：添加 Token
api.interceptors.request.use(config => {
    const token = localStorage.getItem('token');
    if (token) {
        config.headers.Authorization = `Bearer ${token}`;
    }
    return config;
}, error => {
    return Promise.reject(error);
});

// 响应拦截器：处理错误
api.interceptors.response.use(response => {
    return response;
}, error => {
    if (error.response) {
        if (error.response.status === 401) {
            localStorage.removeItem('token');
            window.location.href = '/login';
        } else {
            ElMessage.error(error.response.data.message || '发生错误');
        }
    } else {
        ElMessage.error('网络错误');
    }
    return Promise.reject(error);
});

export default api;
