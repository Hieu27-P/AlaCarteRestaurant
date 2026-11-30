---
name: crud-from-swagger
description: Dựng tính năng CRUD hoàn chỉnh theo kiến trúc Feature-Sliced (types, api, TanStack Query hooks, Zod validation, giao diện chuẩn Sapo FnB Admin, public index.ts, route, sidebar) dựa trên file swagger trong frontend/docs. Dùng khi người dùng yêu cầu làm CRUD/trang quản lý cho một resource như Categories, MenuItems, Modifiers, DiningTables, Users, DailyShifts.
---

# Skill: Xây dựng tính năng CRUD hoàn chỉnh từ Swagger (Phong cách Sapo FnB Admin)

Khi người dùng gọi skill này kèm tên một tài nguyên (ví dụ: `Categories`, `MenuItems`, `Modifiers`, `DiningTables`, `Users`), thực hiện tuần tự 7 bước dưới đây và tuân thủ toàn bộ quy tắc kiến trúc. Nếu file swagger thiếu thông tin, mơ hồ hoặc mâu thuẫn: **dừng lại và hỏi người dùng, tuyệt đối không tự bịa**.

---

## Bước 0: Kiểm tra hạ tầng & Design System đã có

Trước khi tạo file mới, kiểm tra các module nền tảng trong `frontend/src/`:
- **Cấu hình & Thư viện lõi:**
  - `src/config/env.ts` (`VITE_API_BASE_URL`)
  - `src/lib/axios.ts` (`apiClient` + interceptor gắn JWT Bearer Token & chuẩn hóa lỗi)
  - `src/lib/react-query.ts` (`queryClient`)
  - `src/lib/zod.ts` (cấu hình schema & thông báo lỗi tiếng Việt dùng chung)
- **Global Types, Hooks & Utils:**
  - `src/types/` (`ApiResponse<T>`, `PaginatedResponse<T>`, `PaginationParams`, `ApiError`)
  - `src/hooks/` (`useDebounce.ts`, `useClickOutside.ts`)
  - `src/utils/` (`formatCurrency.ts` định dạng chuẩn `130,000 đ`, `formatDate.ts`)
- **Shared UI & Layout (`src/components/`):**
  - `src/components/ui/` (`Button`, `Input`, `Select`, `Checkbox`, `Switch`, `Modal`, `ConfirmDialog`, `Table`, `Badge`, `Skeleton`, `EmptyState`, `ErrorState`, `Pagination`)
  - `src/components/layouts/` (`MainLayout.tsx`, `Sidebar.tsx`, `Navbar.tsx`) và `src/app/routes/`
- **Feature mẫu:** Kiểm tra xem trong `src/features/` đã có tính năng CRUD chuẩn nào chưa (ví dụ `src/features/categories/`). Nếu có, **bám sát 100% cấu trúc thư mục, quy ước đặt tên và giao diện của feature đó**.

---

## Bước 1: Đọc & Phân tích Schema Swagger

- Mở file `*-swagger.json` tương ứng trong `frontend/docs/`.
- Xác định chính xác toàn bộ thông tin sau:
  - **Endpoints:** `GET` danh sách, `GET /{id}` (nếu có), `POST` tạo mới, `PUT`/`PATCH` cập nhật, `DELETE` xóa (hoặc endpoint cập nhật trạng thái nhanh như `PATCH /{id}/availability`).
  - **Request / Response DTOs:** Tên từng field, kiểu dữ liệu, `nullable`, bắt buộc (`required`), giới hạn độ dài (`maxLength`), giá trị `min`/`max`, `enum`.
  - **Query Parameters:** Tham số phân trang (`page`, `pageSize`), tìm kiếm (`search`, `keyword`), bộ lọc (`categoryId`, `availabilityStatus`, `isActive`, `role`...) và sắp xếp (`sortBy`, `sortOrder`).
- Nếu thiếu endpoint hoặc DTO cần thiết: **dừng và hỏi người dùng**.

---

## Bước 2: Khởi tạo cấu trúc Feature & Tạo Types (`src/features/<feature>/types/`)

Tạo thư mục nghiệp vụ độc lập theo chuẩn Feature-Sliced (tên thư mục dạng số nhiều, viết thường, ví dụ `src/features/categories/`, `src/features/menu-items/`):

```text
src/features/<feature>/
├── api/
│   ├── <resource>.api.ts       # Các hàm gọi HTTP thuần qua apiClient
│   └── use<Resource>s.ts       # Query keys + TanStack Query hooks (useQuery, useMutation)
├── components/
│   ├── <Resource>ListPage.tsx  # Trang quản lý chính (Page Header + KPI Strip + Filter & Table Card + Pagination)
│   ├── <Resource>Table.tsx     # Bảng dữ liệu Desktop chuẩn Sapo (tách riêng nếu nhiều cột)
│   └── <Resource>FormModal.tsx # Modal Tạo mới / Cập nhật (validate bằng Zod)
├── hooks/                      # Custom hooks nội bộ (vd: use<Resource>Filters.ts - nếu cần)
├── stores/                     # Zustand store nội bộ (chỉ tạo khi có state UI phức tạp)
├── types/
│   └── <resource>.types.ts     # Response DTO, Create/Update DTO, Query Params
└── index.ts                    # Public API: Chỉ export những gì bên ngoài được phép dùng
```

- Trong `src/features/<feature>/types/<resource>.types.ts`, định nghĩa đầy đủ:
  - `<Resource>Dto` (dữ liệu trả về từ API)
  - `Create<Resource>Request` (payload tạo mới)
  - `Update<Resource>Request` (payload cập nhật)
  - `<Resource>QueryParams` (tham số lọc, tìm kiếm, phân trang nếu API hỗ trợ)
- Khớp 100% swagger, khai báo đúng `T | null` cho field nullable và `?` cho field optional. **Cấm dùng `any`**.

---

## Bước 3: Tạo tầng API & TanStack Query Hooks (`src/features/<feature>/api/`)

1. **Tạo `src/features/<feature>/api/<resource>.api.ts`:**
   - Chỉ import `apiClient` từ `@/lib/axios` (cấm import `axios` trực tiếp).
   - Viết các hàm thuần: `get<Resource>s`, `get<Resource>ById` (nếu có), `create<Resource>`, `update<Resource>`, `delete<Resource>` với kiểu tham số và kiểu trả về chặt chẽ từ `../types/<resource>.types`.
   - Không tự đọc `error.response` ở đây; interceptor của `apiClient` đã chuẩn hóa lỗi về `{ message: string; status?: number; errors?: Record<string, string[]> }`.

2. **Tạo `src/features/<feature>/api/use<Resource>s.ts`:**
   - Định nghĩa `queryKeys` chuẩn để quản lý cache:
     ```ts
     export const <resource>Keys = {
       all: ['<feature>'] as const,
       lists: () => [...<resource>Keys.all, 'list'] as const,
       list: (params?: <Resource>QueryParams) => [...<resource>Keys.lists(), params] as const,
       details: () => [...<resource>Keys.all, 'detail'] as const,
       detail: (id: number | string) => [...<resource>Keys.details(), id] as const,
     };
     ```
   - Viết hook `use<Resource>s(params)` dùng `useQuery` để lấy danh sách (dùng `placeholderData: keepPreviousData` nếu có phân trang).
   - Viết các mutation hooks `useCreate<Resource>()`, `useUpdate<Resource>()`, `useDelete<Resource>()` dùng `useMutation`:
     - `onSuccess`: gọi `queryClient.invalidateQueries({ queryKey: <resource>Keys.lists() })` và hiện thông báo thành công qua `toast.success(...)` (`sonner`).
     - `onError`: hiện thông báo lỗi qua `toast.error(error.message)`.

---

## Bước 4: Dựng Giao diện Feature theo chuẩn Sapo FnB Admin (`src/features/<feature>/components/`)

### Quy chuẩn Hệ thống Thiết kế Sapo FnB Admin (Bắt buộc)
Giao diện phải mang đúng tinh thần của màn hình quản trị **Sapo FnB (Tịnh Mộc Chay)**: sáng sủa, phẳng, phân tách khối rõ ràng bằng nền tương phản và viền mảnh, tối ưu thao tác nhanh cho nhân viên/chủ quán.

- **Bảng màu chuẩn (Color Tokens):**
  - **Sidebar điều hướng:** Nền xanh đen đặc trưng `bg-[#182537]`, mục đang chọn (`active`) nền xanh dương `bg-[#0088FF]` chữ `text-white`, mục thường `text-slate-300` hover `bg-white/5`.
  - **Nền trang chính (Main Canvas):** Xám sáng dịu mắt `bg-[#F0F2F5]`.
  - **Bề mặt Card / Bảng / Modal:** Trắng tinh `bg-white`, viền mảnh `border border-[#DFE4E8]` (`border-slate-200`).
  - **Màu nhấn chính (Primary - Sapo Blue):** `bg-[#0088FF] hover:bg-[#0073D9] text-white` cho các nút hành động chính (`+ Thêm mặt hàng`, `+ Thêm mới`, `Lưu`, `Xác nhận`).
  - **Màu nền chọn nhẹ (Soft Selection Tint):** `bg-[#EBF5FF] border-[#99CEFF]` dùng cho hàng/tab đang chọn hoặc khối hướng dẫn nhanh.
  - **Màu chữ:** Tiêu đề & nội dung chính `text-[#1E293B]` (`text-slate-800`); nhãn phụ & tiêu đề cột `text-[#64748B]` (`text-slate-500`).
  - **Màu trạng thái (Semantic Badges):**
    - Xanh ngọc (`bg-emerald-50 text-emerald-700 border-emerald-200`): *Còn món / Đang hoạt động / Hoàn tất*.
    - Đỏ (`bg-rose-50 text-rose-700 border-rose-200`): *Hết món / Ngừng bán / Đã hủy*.
    - Vàng cam (`bg-amber-50 text-amber-700 border-amber-200`): *Chờ xử lý / Cảnh báo kiêng kỵ*.
- **Hình khối & Viền (Geometry):**
  - Bo góc gọn gàng: `rounded` (`4px`) cho nút bấm, ô nhập liệu, dropdown lọc; `rounded-md` (`6px`) cho khung thẻ trắng, bảng dữ liệu và modal.
  - **Cấm dùng** `rounded-xl`, `rounded-2xl`, `rounded-full` (ngoại trừ icon tròn nhỏ `w-7 h-7 rounded-full` trong dải chỉ số KPI hoặc chấm trạng thái `w-2 h-2 rounded-full`).
  - **Không dùng đổ bóng nặng** (`shadow-md`, `shadow-lg`); chỉ phân tách khối bằng viền `border border-slate-200`.
- **Mật độ chữ & Định dạng số:**
  - Tiêu đề trang (`H1`): `text-lg font-semibold text-slate-800` (18px).
  - Tiêu đề khối (`H2`): `text-xs font-semibold uppercase tracking-wider text-slate-700`.
  - Chữ nội dung & ô bảng: `text-sm` (14px); nhãn phụ & badge: `text-xs` (12px).
  - Tiền tệ VND bắt buộc hiển thị qua `@/utils/formatCurrency` theo chuẩn dấu phẩy + dấu cách + `đ` (ví dụ: `130,000 đ`).

### 1. Trang quản lý chính (`<Resource>ListPage.tsx`)
Bố cục dọc chuẩn 3 tầng trên nền `bg-[#F0F2F5] p-4 space-y-4`:
- **Tầng 1 — Thanh hành động đầu trang (Page Action Bar):**
  - Bên trái: Tiêu đề `H1` (ví dụ: *Danh sách mặt hàng*, *Danh mục thực đơn*).
  - Bên phải: Nút hành động chính `+ Thêm <tài nguyên>` (`bg-[#0088FF] hover:bg-[#0073D9] text-white rounded px-3.5 py-2 text-sm font-medium`).
- **Tầng 2 — Dải chỉ số tổng quan (KPI Summary Strip - áp dụng khi resource có số liệu thống kê như Món ăn, Bàn, Đơn hàng):**
  - Khung thẻ trắng `bg-white border border-slate-200 rounded-md p-3.5`, chia cột đều bằng `grid grid-cols-2 md:grid-cols-4 divide-y md:divide-y-0 md:divide-x divide-slate-200`.
  - Mỗi ô chỉ số hiển thị: icon tròn nền nhạt (`w-8 h-8 rounded-full bg-slate-100 text-slate-600`) bên trái; bên phải gồm nhãn phụ `text-xs text-slate-500` ở trên và con số in đậm `text-base font-semibold text-slate-800` ở dưới (có thể gắn viền nhấn trái `border-l-4` màu sắc phân nhóm).
- **Tầng 3 — Khối Dữ liệu hợp nhất (Filter Bar + Data Table Card):**
  - Đặt toàn bộ thanh lọc và bảng dữ liệu trong **một khung thẻ trắng thống nhất** `bg-white border border-slate-200 rounded-md overflow-hidden`:
  - **Thanh công cụ lọc (Filter Toolbar - `p-3 border-b border-slate-200 flex flex-wrap items-center gap-2.5`):**
    - Ô tìm kiếm nhanh có icon kính lúp bên trái (`h-9 rounded border-slate-300 text-sm`), dùng `useDebounce` (`@/hooks/useDebounce`) nếu API hỗ trợ tìm kiếm server, hoặc lọc client nếu không có.
    - Các dropdown lọc (`Select` nền trắng, viền `border-slate-300 rounded h-9 text-sm`, tương tự style *"Hôm nay"* / *"Không so sánh"* trên Sapo) để lọc theo Danh mục, Trạng thái còn/hết món...
  - **Khu vực hiển thị dữ liệu (Responsive):**
    - **Desktop (`hidden md:block`):** Bảng `Table` (`@/components/ui`) với header `bg-[#F8FAFC] border-b border-slate-200 text-xs font-semibold text-slate-600`, các dòng dữ liệu `text-sm text-slate-800 border-b border-slate-100 hover:bg-[#F4F9FF]` (ánh xanh Sapo nhẹ khi hover). Cột thao tác bên phải gồm nút **Sửa** và **Xóa** gọn gàng.
    - **Mobile / Tablet dọc (`md:hidden`):** Danh sách thẻ xếp dọc `divide-y divide-slate-200 p-3` hiển thị đầy đủ thông tin chính, badge trạng thái và nút thao tác tối thiểu `36px–44px` dễ chạm.
    - **Phân trang:** Thanh footer của thẻ trắng (`px-3 py-2.5 bg-white border-t border-slate-200`) dùng `Pagination` (`@/components/ui`) nếu swagger có hỗ trợ.
  - **Đủ 3 trạng thái dữ liệu (bên trong khối thẻ trắng):**
    - **Loading (`isLoading`):** Hiển thị `Skeleton` đồng bộ với cấu trúc bảng/thẻ.
    - **Error (`isError`):** Hiển thị `ErrorState` kèm thông báo `error.message` và nút **"Thử lại"** gọi `refetch()`.
    - **Empty (`items.length === 0`):** Hiển thị `EmptyState` với thông báo rõ ràng và nút gợi ý `+ Thêm mới` màu `#0088FF`.
- **Hành động trên từng dòng/thẻ:**
  - Nút **Sửa**: mở `<Resource>FormModal` với dữ liệu cũ điền sẵn.
  - Nút **Xóa**: mở `ConfirmDialog` (`@/components/ui`) trước khi gọi `deleteMutation.mutate(id)`.

### 2. Modal Tạo mới / Cập nhật (`<Resource>FormModal.tsx`)
- Dùng `Modal` (`@/components/ui`) nền trắng, header có viền dưới `border-b border-slate-200`, footer có nút **Hủy** (nền trắng viền `border-slate-300`) và nút **Lưu** (`bg-[#0088FF] text-white`).
- Validate bằng `zod` (`@/lib/zod`) khớp 100% ràng buộc swagger (`required`, `maxLength`, `min`/`max`, định dạng số). Hiển thị lỗi inline `text-xs text-rose-600 mt-1` ngay dưới từng field.
- Khóa nút Submit (`disabled={isPending}`) và hiện trạng thái `Đang lưu...` khi mutation đang chạy.
- Field nullable (ví dụ `categoryId`, `note`) cho phép để trống (`null` đúng theo swagger).
- Field khóa ngoại tham chiếu tới resource khác dùng `Select` lấy dữ liệu qua **Public API** của feature tương ứng (ví dụ: `import { useCategories } from '@/features/categories'`).
- Field tiền tệ (như `basePrice`, `appPrice`, `extraPrice`) hiển thị định dạng VND qua `@/utils/formatCurrency`.
- Field ảnh (`imageUrl`): hỏi người dùng nên nhập URL hay upload file nếu swagger chưa rõ; hiển thị khung ảnh xem trước (`rounded border border-slate-200`).
- **Tuyệt đối không** gọi `axios` hoặc `fetch` trong file `.tsx`.

---

## Bước 5: Xuất Public API (`src/features/<feature>/index.ts`)

- Tạo file `src/features/<feature>/index.ts` chỉ export những thành phần bên ngoài feature được phép sử dụng:
  ```ts
  export { <Resource>ListPage } from './components/<Resource>ListPage';
  export { use<Resource>s, <resource>Keys } from './api/use<Resource>s';
  export type { <Resource>Dto } from './types/<resource>.types';
  ```
- **Cấm** export các component nội bộ (`FormModal`, `Table`) hoặc file `*.api.ts` thô ra ngoài nếu không cần thiết.

---

## Bước 6: Đăng ký Route & Menu điều hướng Sapo Sidebar

- **Đăng ký Route:** Mở `src/app/routes/`, import `<Resource>ListPage` từ `@/features/<feature>` (qua `index.ts`), thêm route vào trong `MainLayout` và bọc `ProtectedRoute` đúng vai trò (`Admin`).
- **Đăng ký Menu Sidebar:** Mở `src/components/layouts/Sidebar.tsx`, thêm mục điều hướng mới đúng nhóm nghiệp vụ (kèm icon nét mảnh `18px` từ `lucide-react` và mũi tên `ChevronRight` nếu có menu con) khớp với route vừa khai báo.

---

## Bước 7: Kiểm tra trước khi báo xong

- Chạy `npm run build` và `npm run lint` trong thư mục `frontend/`, sửa hết toàn bộ lỗi TypeScript và ESLint.
- Tự rà lại toàn bộ checklist:
  1. Đúng cấu trúc `src/features/<feature>/{api,components,hooks,types,index.ts}`, không import xuyên rào cản `index.ts`.
  2. Đủ 3 trạng thái (`Loading`, `Empty`, `Error`), CRUD hoạt động trọn vẹn, validate Zod khớp swagger.
  3. Không có `any`, không gọi `axios`/`fetch` trong `.tsx`, base URL lấy từ `src/config/env.ts`.
  4. Giao diện chuẩn phong cách **Sapo FnB Admin**: nền canvas `#F0F2F5`, thẻ trắng `bg-white border-slate-200 rounded-md`, nút chính xanh dương `#0088FF`, hover dòng `#F4F9FF`, định dạng tiền `130,000 đ`, không dùng bo góc lớn (`rounded-xl`/`2xl`) hay đổ bóng nặng.
- Tóm tắt ngắn gọn danh sách file đã tạo/sửa và các giả định (nếu có) để người dùng duyệt.