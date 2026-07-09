# BasicAPI

BasicAPI là project ASP.NET Core Web API quản lý Product và Category.

## AdvancedAPI - Day 04

Day 04 tập trung vào audit, soft delete, restore product và log request/response khi gọi API.

## Nội dung chính

- Product và Category có audit fields: `CreatedAt`, `UpdatedAt`, `DeletedAt`, `IsDeleted`.
- Delete Product/Category chuyển sang soft delete, không xóa hẳn khỏi database.
- API list/detail chỉ trả dữ liệu chưa bị xóa.
- Thêm endpoint restore product đã xóa.
- Có log console khi gọi API.

## Công nghệ

- ASP.NET Core Web API
- .NET 9
- Entity Framework Core
- PostgreSQL
- Swagger / OpenAPI

## Base URL

```text
https://localhost:{port}
```

Swagger:

```text
https://localhost:{port}/swagger
```

## API Products

### GET `/api/products`

Lấy danh sách product chưa bị xóa. Có hỗ trợ search, filter, pagination, sort.

### GET `/api/products/{id}`

Lấy chi tiết product chưa bị xóa.

### POST `/api/products`

Tạo product mới và tự set `CreatedAt`, `UpdatedAt`.

### PUT `/api/products/{id}`

Cập nhật product và tự set `UpdatedAt`.

### DELETE `/api/products/{id}`

Soft delete product: set `IsDeleted = true`, `DeletedAt`, `UpdatedAt`.

### PATCH `/api/products/{id}/restore`

Khôi phục product đã xóa: set `IsDeleted = false`, `DeletedAt = null`, cập nhật `UpdatedAt`.

## API Categories

### GET `/api/categories`

Lấy danh sách category chưa bị xóa.

### GET `/api/categories/{id}`

Lấy chi tiết category chưa bị xóa.

### POST `/api/categories`

Tạo category mới và tự set audit.

### PUT `/api/categories/{id}`

Cập nhật category và tự set `UpdatedAt`.

### DELETE `/api/categories/{id}`

Soft delete category.

## Log Console

Khi gọi API sẽ có log trong console:

```text
[API Request] GET /api/products
[API Response] GET /api/products - StatusCode: 200
```

## Commit

```text
AdvancedAPI-Day04
```
