# BasicAPI

BasicAPI là project ASP.NET Core Web API dùng để quản lý sản phẩm và danh mục sản phẩm.

## Mục tiêu

- Tạo Web API bằng ASP.NET Core
- Hiểu Controller, Service, Repository, DTO
- Làm việc với Entity Framework Core và PostgreSQL
- Test API bằng Swagger và Postman
- Quản lý Product và Category

## Công nghệ sử dụng

- ASP.NET Core Web API
- .NET 9
- Entity Framework Core
- PostgreSQL
- Npgsql
- Swagger / OpenAPI
- Postman
- VS Code

## Base URL

Khi chạy local, API thường có dạng:

```text
https://localhost:{port}
```

Ví dụ:

```text
https://localhost:7000
```

Swagger UI:

```text
https://localhost:{port}/swagger
```

## Quy tắc dữ liệu

### Product

- `name` không được để trống.
- `price` phải lớn hơn `0`.
- `categoryId` phải tồn tại trong bảng `Categories`.
- Không được tạo 2 sản phẩm cùng `name` trong cùng một `categoryId`.
- Một tên sản phẩm có thể xuất hiện ở category khác nhau.

Ví dụ hợp lệ:

- `Cà phê sữa` trong category `Đồ uống`
- `Cà phê sữa` trong category `Đồ ăn`

Ví dụ không hợp lệ:

- `Cà phê sữa` lặp lại 2 lần trong category `Đồ uống`

### Category

- `name` không được để trống.
- Không được tạo 2 category cùng tên.

## API Health

### GET `/api/health`

Kiểm tra API có đang chạy hay không.

#### Response 200

```json
{
  "status": "Success",
  "message": "API is running"
}
```

## API Info

### GET `/api/info`

Lấy thông tin project.

#### Response 200

```json
{
  "project": "BasicAPI",
  "version": "1.0.0",
  "framework": ".NET 9",
  "author": "Nguyen Chi Bao",
  "serverTime": "2026-07-08T16:00:00"
}
```

## API Categories

### GET `/api/categories`

Lấy danh sách tất cả category.

#### Response 200

```json
[
  {
    "id": 1,
    "name": "Đồ uống"
  },
  {
    "id": 2,
    "name": "Đồ ăn"
  }
]
```

### GET `/api/categories/{id}`

Lấy chi tiết một category theo id.

#### Path Parameters

| Tên | Kiểu | Bắt buộc | Mô tả |
| --- | --- | --- | --- |
| `id` | int | Có | Id của category |

#### Response 200

```json
{
  "id": 1,
  "name": "Đồ uống"
}
```

#### Response 404

Không tìm thấy category.

### POST `/api/categories`

Thêm category mới.

#### Request Body

```json
{
  "name": "Đồ uống"
}
```

#### Response 201

```json
{
  "id": 1,
  "name": "Đồ uống"
}
```

#### Response 400

Trường hợp category bị trùng tên hoặc dữ liệu không hợp lệ.

```json
"Tên danh mục đã tồn tại."
```

## API Products

### GET `/api/products`

Lấy danh sách tất cả product, bao gồm thông tin category.

#### Response 200

```json
[
  {
    "id": 1,
    "name": "Cà phê sữa",
    "price": 25000,
    "categoryId": 1,
    "categoryName": "Đồ uống"
  },
  {
    "id": 2,
    "name": "Bánh mì thịt",
    "price": 20000,
    "categoryId": 2,
    "categoryName": "Đồ ăn"
  }
]
```

### GET `/api/products/{id}`

Lấy chi tiết một product theo id.

#### Path Parameters

| Tên | Kiểu | Bắt buộc | Mô tả |
| --- | --- | --- | --- |
| `id` | int | Có | Id của product |

#### Response 200

```json
{
  "id": 1,
  "name": "Cà phê sữa",
  "price": 25000,
  "categoryId": 1,
  "categoryName": "Đồ uống"
}
```

#### Response 404

Không tìm thấy product.

### POST `/api/products`

Thêm product mới.

#### Request Body

```json
{
  "name": "Cà phê sữa",
  "price": 25000,
  "categoryId": 1
}
```

#### Response 201

```json
{
  "id": 1,
  "name": "Cà phê sữa",
  "price": 25000,
  "categoryId": 1,
  "categoryName": "Đồ uống"
}
```

#### Response 400

Category không tồn tại:

```json
"Danh mục không tồn tại."
```

Product bị trùng tên trong cùng category:

```json
"Sản phẩm đã tồn tại trong danh mục này."
```

### PUT `/api/products/{id}`

Cập nhật product theo id.

#### Path Parameters

| Tên | Kiểu | Bắt buộc | Mô tả |
| --- | --- | --- | --- |
| `id` | int | Có | Id của product cần sửa |

#### Request Body

```json
{
  "name": "Cà phê đen",
  "price": 22000,
  "categoryId": 1
}
```

#### Response 200

```json
{
  "id": 1,
  "name": "Cà phê đen",
  "price": 22000,
  "categoryId": 1,
  "categoryName": "Đồ uống"
}
```

#### Response 400

Category không tồn tại:

```json
"Danh mục không tồn tại."
```

Product bị trùng tên trong cùng category:

```json
"Sản phẩm đã tồn tại trong danh mục này."
```

#### Response 404

Không tìm thấy product cần sửa.

### DELETE `/api/products/{id}`

Xóa product theo id.

#### Path Parameters

| Tên | Kiểu | Bắt buộc | Mô tả |
| --- | --- | --- | --- |
| `id` | int | Có | Id của product cần xóa |

#### Response 204

Xóa product thành công, không trả body.

#### Response 404

Không tìm thấy product cần xóa.

## Script thêm dữ liệu mẫu

### Thêm 2 category và 5 product

```sql
INSERT INTO "Categories" ("Name")
VALUES
    ('Đồ uống'),
    ('Đồ ăn');

INSERT INTO "Products" ("Name", "Price", "CategoryId")
VALUES
    ('Cà phê sữa', 25000, (SELECT "Id" FROM "Categories" WHERE "Name" = 'Đồ uống' LIMIT 1)),
    ('Trà đào', 30000, (SELECT "Id" FROM "Categories" WHERE "Name" = 'Đồ uống' LIMIT 1)),
    ('Nước cam', 35000, (SELECT "Id" FROM "Categories" WHERE "Name" = 'Đồ uống' LIMIT 1)),
    ('Bánh mì thịt', 20000, (SELECT "Id" FROM "Categories" WHERE "Name" = 'Đồ ăn' LIMIT 1)),
    ('Cơm gà', 45000, (SELECT "Id" FROM "Categories" WHERE "Name" = 'Đồ ăn' LIMIT 1));
```

### Tìm product bị trùng trong cùng category

```sql
SELECT "Name", "CategoryId", COUNT(*)
FROM "Products"
GROUP BY "Name", "CategoryId"
HAVING COUNT(*) > 1;
```

## Migration và Database

Sau khi thay đổi model hoặc cấu hình database, chạy:

```powershell
dotnet ef migrations add TenMigration --project BasicAPI/BasicAPI.csproj
dotnet ef database update --project BasicAPI/BasicAPI.csproj
```

Ví dụ migration tạo unique index cho product name trong category:

```powershell
dotnet ef migrations add AddUniqueProductNamePerCategory --project BasicAPI/BasicAPI.csproj
dotnet ef database update --project BasicAPI/BasicAPI.csproj
```

## Ghi chú build

Nếu gặp lỗi:

```text
Your Windows doesn't fully support CET. Please install all available Windows updates.
```

Đây là lỗi môi trường Windows/.NET SDK, không phải lỗi logic API. Cần cập nhật Windows hoặc dùng đúng SDK .NET 9 theo `global.json`.

![1783480592456](image/README/1783480592456.png)
