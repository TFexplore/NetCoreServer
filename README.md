# Server 项目说明

这是一个基于 .NET 8 构建的后端服务项目，旨在提供一个健壮、可扩展且易于维护的API服务。项目集成了数据库操作、JWT 认证、全局异常处理和请求参数校验等常用功能，为快速开发后端应用提供了基础框架。

## 主要技术栈

- **.NET 8**: 微软最新的 .NET 框架，提供高性能和跨平台能力。
- **SqlSugarCore**: 强大的 ORM 框架，简化数据库操作，支持多种数据库类型。
- **System.IdentityModel.Tokens.Jwt**: 用于处理 JWT (JSON Web Token) 认证。
- **Newtonsoft.Json**: 流行的 JSON 序列化和反序列化库。

## 核心功能

- **数据库集成**:
  - 使用 `SqlSugarCore` 进行数据库操作。
  - `DbManager` 类作为单例模式管理数据库连接，支持动态切换连接字符串和数据库类型。
  - 启动时自动扫描 `Model` 命名空间下的实体类并创建或更新数据库表结构（Code First）。
- **API 行为增强**:
  - **全局异常处理**: 通过 `GlobalExceptionMiddleware` 统一捕获和处理未处理的异常，返回统一的错误响应格式。
  - **请求参数校验**: `ValidationFilter` 自动校验控制器方法的模型状态，对无效的请求参数返回统一的错误信息。
  - **统一API响应**: `ApiResponse` 类定义了统一的API响应格式，包括成功/失败状态、消息和数据。
- **用户认证与授权**:
  - **JWT 认证**: `JwtHelper` 提供从 JWT Token 中提取用户ID的功能。
  - **用户授权**: `UserAuthorizeAttribute` 作为自定义授权过滤器，用于验证请求的 JWT Token，并从 Token 中获取用户ID。

## 项目结构概览

- `Program.cs`: 项目的入口文件负责服务的构建、中间件配置和数据库初始化。
- `Server.csproj`: 项目文件，定义了项目的依赖项和构建配置。
- `Common/`: 包含项目通用的辅助类、工具类和基础组件。
  - `DB/`: 数据库相关的管理和操作类，如 `DbManager`。
  - `Middleware/`: 自定义 ASP.NET Core 中间件，如 `GlobalExceptionMiddleware` 和 `ValidationFilter`。
  - `Utils/`: 通用工具类，如 `Logger`。
  - `ApiResponse.cs`: 定义统一的API响应结构。
  - `JwtHelper.cs`: JWT Token 处理工具。
  - `Singleton.cs`: 单例模式基类。
  - `UserAuthorizeAttribute.cs`: 自定义用户授权属性。
- `Controllers/`: 包含 API 控制器，例如 `WeatherForecastController` 作为示例。
- `Model/`: 存放数据库实体类（ORM 模型）。
- `Service/`: 存放业务逻辑服务类。

## 如何运行

1. **克隆仓库**:
   ```bash
   git clone https://github.com/TFexplore/NetCoreServer.git
   cd Server
   ```
2. **配置数据库连接**:
   编辑 `appsettings.json` 或 `appsettings.Development.json`，根据你的数据库类型和连接信息修改 `DbManager` 中的默认连接字符串。
   默认配置为 SQL Server LocalDB。
3. **运行项目**:
   ```bash
   dotnet run
   ```
   或者在 Visual Studio 中打开 `Server.sln` 解决方案并运行。

## API 文档

项目启动后，可以通过访问 `https://localhost:xxxx/swagger` (如果配置了 Swagger) 或直接调用 API 端点进行测试。

## 贡献

欢迎提交 Pull Request 或 Issue 来改进此项目。
