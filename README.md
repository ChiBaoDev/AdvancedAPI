# BasicAPI

BasicAPI là project ASP.NET Core Web API dùng để quản lý sản phẩm và danh mục sản phẩm.

## AdvancedAPI - Day 03

Day 03 tập trung hoàn thiện quan hệ Product - Category và CRUD cho Category API.

## Mục tiêu

- Category API chạy đủ CRUD: `GET`, `POST`, `PUT`, `DELETE`.
- Product response trả thêm `categoryName`.
- Product khi lấy danh sách hoặc chi tiết có include thông tin Category.
- Validate không tạo hoặc cập nhật category trùng tên.
- Validate product phải thuộc category tồn tại.

## Công nghệ

- ASP.NET Core Web API
- .NET 9
- Entity Framework Core
- PostgreSQL
- Swagger / OpenAPI
- Postman

## Base URL

```text
https://localhost:{port}
```

Swagger:

```text
https://localhost:{port}/swagger
```

## API Categories

### GET `/api/categories`

Lấy danh sách category.

### GET `/api/categories/{id}`

Lấy chi tiết category theo id.

### POST `/api/categories`

Tạo category mới.

Request body:

```json
{
  "name": "Đồ uống"
}
```

### PUT `/api/categories/{id}`

Cập nhật category.

Request body:

```json
{
  "name": "Đồ ăn"
}
```

### DELETE `/api/categories/{id}`

Xóa category theo id.

## API Products

### GET `/api/products`

Lấy danh sách product, có hỗ trợ search, filter, pagination và sort.

Query mẫu:

```http
GET /api/products?search=cà&categoryId=1&page=1&pageSize=10&sortBy=price&sortOrder=desc
```

Response product có `categoryName`:

```json
{
  "id": 1,
  "name": "Cà phê sữa",
  "price": 25000,
  "categoryId": 1,
  "categoryName": "Đồ uống"
}
```

### GET `/api/products/{id}`

Lấy chi tiết product theo id, có trả `categoryName`.

### POST `/api/products`

Tạo product mới.

```json
{
  "name": "Cà phê sữa",
  "price": 25000,
  "categoryId": 1
}
```

### PUT `/api/products/{id}`

Cập nhật product.

### DELETE `/api/products/{id}`

Xóa product theo id.

## Ghi chú

- `categoryId` của product phải tồn tại.
- Không tạo 2 product cùng `name` trong cùng một category.
- Không tạo 2 category cùng tên.
- `pageSize` được giới hạn tối đa `100`.

## Commit

```text
AdvancedAPI-Day03
```
