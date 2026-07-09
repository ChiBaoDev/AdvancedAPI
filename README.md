# BasicAPI

BasicAPI là project ASP.NET Core Web API dùng để quản lý sản phẩm và danh mục sản phẩm.

## AdvancedAPI - Day 02

Bài thực hành ngày 2 tập trung vào API list Product với search, filter, pagination và sort.

## Mục tiêu Day 02

- Tạo endpoint `GET /api/products?search=&categoryId=&page=&pageSize=&sortBy=&sortOrder=`.
- Tạo `ProductQueryDto` để nhận query string.
- Trả dữ liệu phân trang gồm `items`, `totalItems`, `totalPages`, `page`, `pageSize`.
- Hỗ trợ search theo tên sản phẩm.
- Hỗ trợ filter theo `categoryId`.
- Hỗ trợ pagination với `page` và `pageSize`.
- Hỗ trợ sort theo `name` hoặc `price`, với `sortOrder=asc|desc`.
- Mini challenge: giới hạn `pageSize` tối đa `100`.
- Chuẩn bị Postman có ít nhất 8 case test list Product.
- Commit cuối ngày: `AdvancedAPI-Day02`.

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

### GET `/api/products?search=&categoryId=&page=&pageSize=&sortBy=&sortOrder=`

Lấy danh sách product có hỗ trợ search, filter, pagination và sort.

#### Query Parameters

| Tên | Kiểu | Bắt buộc | Giá trị mặc định | Mô tả |
| --- | --- | --- | --- | --- |
| `search` | string | Không | null | Tìm kiếm theo tên product. |
| `categoryId` | int | Không | null | Lọc product theo category. |
| `page` | int | Không | `1` | Trang cần lấy. Nếu nhỏ hơn `1` sẽ được đưa về `1`. |
| `pageSize` | int | Không | `10` | Số item mỗi trang. Nếu nhỏ hơn `1` sẽ được đưa về `1`, nếu lớn hơn `100` sẽ được giới hạn về `100`. |
| `sortBy` | string | Không | `id` | Field dùng để sort. Hỗ trợ `name`, `price`. Mặc định sort theo `id`. |
| `sortOrder` | string | Không | `asc` | Thứ tự sort. Hỗ trợ `asc`, `desc`. |

#### Ví dụ request

```http
GET /api/products?search=cà&categoryId=1&page=1&pageSize=10&sortBy=price&sortOrder=desc
```

#### Response 200

```json
{
  "success": true,
  "message": "Get products successfully",
  "data": {
    "items": [
      {
        "id": 3,
        "name": "Nước cam",
        "price": 35000,
        "categoryId": 1,
        "categoryName": "Đồ uống"
      },
      {
        "id": 1,
        "name": "Cà phê sữa",
        "price": 25000,
        "categoryId": 1,
        "categoryName": "Đồ uống"
      }
    ],
    "totalItems": 2,
    "totalPages": 1,
    "page": 1,
    "pageSize": 10
  }
}
```

#### Các case Postman list Product cần có

| # | Case | Request mẫu | Kết quả mong đợi |
| --- | --- | --- | --- |
| 1 | Lấy danh sách mặc định | `GET /api/products` | Trả `items`, `totalItems`, `totalPages`. |
| 2 | Search theo tên | `GET /api/products?search=cà` | Chỉ trả product có tên chứa `cà`. |
| 3 | Filter theo category | `GET /api/products?categoryId=1` | Chỉ trả product thuộc category `1`. |
| 4 | Pagination trang 1 | `GET /api/products?page=1&pageSize=2` | Trả tối đa 2 item đầu tiên. |
| 5 | Pagination trang 2 | `GET /api/products?page=2&pageSize=2` | Trả dữ liệu trang 2. |
| 6 | Sort theo name tăng dần | `GET /api/products?sortBy=name&sortOrder=asc` | Product được sắp xếp theo tên A-Z. |
| 7 | Sort theo price giảm dần | `GET /api/products?sortBy=price&sortOrder=desc` | Product được sắp xếp theo giá giảm dần. |
| 8 | Giới hạn pageSize tối đa 100 | `GET /api/products?pageSize=999` | Response có `pageSize` bằng `100`. |
| 9 | Kết hợp search/filter/pagination/sort | `GET /api/products?search=cà&categoryId=1&page=1&pageSize=5&sortBy=price&sortOrder=desc` | Trả đúng dữ liệu sau khi áp dụng đủ điều kiện. |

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

## Sản phẩm nộp cuối ngày

- Commit: `AdvancedAPI-Day02`.
- API list Product có search/filter/pagination/sort.
- `ProductQueryDto` dùng cho query string của list Product.
- `PagedResult<T>` trả `items`, `totalItems`, `totalPages`, `page`, `pageSize`.
- `pageSize` được giới hạn tối đa `100`.
- Postman collection có ít nhất 8 case list Product.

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
