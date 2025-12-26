import { defineConfig, loadEnv } from 'vite';
import vue from '@vitejs/plugin-vue';
export default defineConfig(function (_a) {
    var mode = _a.mode;
    var env = loadEnv(mode, process.cwd(), '');
    // Aspire 注入了服务发现变量。
    // 我们使用它们来配置代理。
    var target = env.services__api__https__0 || env.services__api__http__0 || 'http://localhost:5000';
    console.log('Proxying /api to:', target);
    return {
        plugins: [vue()],
        server: {
            host: true,
            port: parseInt(env.PORT) || 5173,
            proxy: {
                '/api': {
                    target: target,
                    changeOrigin: true,
                    secure: false
                }
            }
        }
    };
});
