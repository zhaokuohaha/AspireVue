# AspireVue

一个基于 .NET Aspire 的模板项目，包含 ASP.NET Core Web API 后端（DDD 架构）和 Vue 3 + Element Plus 前端。

## 项目结构

- **AspireVue.AppHost**: 编排项目，管理解决方案资源。
- **AspireVue.ServiceDefaults**: 用于可观测性和健康检查的共享配置。
- **AspireVue.Api**: 基于 ASP.NET Core Web API 构建的后端 API。
  - **Controllers**: API 端点。
- **AspireVue.Application**: 包含业务逻辑（服务）和 DTO 的应用层。
- **AspireVue.Domain**: 包含实体和仓储接口的领域层。
- **AspireVue.Infrastructure**: 包含数据访问（EF Core SQLite）和仓储实现的基础设施层。
- **AspireVue.Web**: 基于 Vue 3、Vite 和 Element Plus 构建的前端应用。
- **AspireVue.Tests**: 应用层的单元测试。

## 先决条件

- .NET 8.0 或更高版本
- Node.js 18+ 和 npm（前端需要）
- Docker（可选，用于 Aspire 仪表板和未来的容器化）

## 快速开始

1.  **安装前端依赖**:
    ```bash
    cd AspireVue.Web
    npm install
    ```

2.  **运行解决方案**:
    在 Visual Studio 或 VS Code 中打开 `AspireVue.sln` 并运行 `AspireVue.AppHost` 项目。
    
    Or via CLI:
    ```bash
    dotnet run --project AspireVue.AppHost
    ```

3.  **访问应用**:
    Aspire 仪表板将启动，提供 API 和 Web 前端的链接。

## 特性

- **后端**:
  - 整洁架构 / DDD 模式。
  - 使用 EF Core 的 SQLite 数据库。
  - JWT 认证。
  - Serilog 日志。
  - Swagger 文档。
  
- **前端**:
  - Vue 3 + TypeScript + Vite。
  - Element Plus UI 库。
  - 移动端响应式设计。
  - Axios 用于 API 通信。
  - 登录/注册和备忘录管理。

## 架构说明

- **依赖注入**: 服务和仓储在各自的层中注册（`DependencyInjection.cs`）。
- **代理**: Vue 前端使用 Vite 的代理将 `/api` 请求转发到后端，通过 Aspire 环境变量动态配置。
- **数据库**: SQLite 数据库文件 `app.db` 将在首次运行时自动在 API 工作目录中创建。

## 测试

运行单元测试:
```bash
dotnet test
```
