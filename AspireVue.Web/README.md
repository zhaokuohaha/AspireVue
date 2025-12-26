# AspireVue 前端

这是 AspireVue 项目的 Vue 3 前端。

## 设置

1.  安装依赖:
    ```bash
    npm install
    ```

2.  在开发模式下运行（通常由 Aspire 处理）:
    ```bash
    npm run dev
    ```

## 技术栈

- **Vue 3**: 渐进式 JavaScript 框架。
- **Vite**: 下一代前端工具链。
- **TypeScript**: 类型化 JavaScript。
- **Element Plus**: Vue 3 UI 库。
- **Axios**: 基于 Promise 的 HTTP 客户端。
- **Vue Router**: Vue.js 路由。

## 配置

`vite.config.ts` 配置为将 `/api` 请求代理到后端服务。后端 URL 由 Aspire 注入或默认为 `http://localhost:5000`。
