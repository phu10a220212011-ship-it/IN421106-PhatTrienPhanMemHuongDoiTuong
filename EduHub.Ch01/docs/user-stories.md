
# USER STORIES - EDUHUB

## 1. Sinh viên (Student)

### US01: Đăng ký tham gia CLB

As a Student, I want to register for a club,
so that I can participate in club activities.

Acceptance Criteria:
- Sinh viên có thông tin hợp lệ thì đăng ký thành công.
- Sinh viên đã tham gia CLB thì không được đăng ký lại.

### US02: Đăng ký sự kiện

As a Student, I want to register for an event,
so that I can attend the event.

Acceptance Criteria:
- Sự kiện còn chỗ thì cho phép đăng ký.
- Đăng ký thành công thì trạng thái là Pending.

### US03: Check-in sự kiện

As a Student, I want to check in,
so that my attendance is recorded.

Acceptance Criteria:
- Phiếu đã xác nhận thì được check-in.
- Hệ thống ghi nhận thời gian check-in.

## 2. Ban CLB (Club Manager)

### US04: Tạo sự kiện

As a Club Manager, I want to create an event,
so that members can register.

Acceptance Criteria:
- Thông tin hợp lệ thì tạo sự kiện thành công.
- Sức chứa phải lớn hơn 0.

### US05: Xem danh sách thành viên

As a Club Manager, I want to view members,
so that I can manage the club.

Acceptance Criteria:
- Hiển thị danh sách thành viên của CLB.
- Nếu chưa có thành viên thì hiển thị danh sách trống.

## 3. Admin

### US06: Quản lý CLB

As an Admin, I want to manage clubs,
so that club information is maintained.

Acceptance Criteria:
- Admin có thể tạo CLB mới.
- Tên CLB không được để trống.

### US07: Phê duyệt thành viên

As an Admin, I want to approve members,
so that membership can be controlled.

Acceptance Criteria:
- Admin có thể phê duyệt yêu cầu hợp lệ.
- Yêu cầu không hợp lệ phải bị từ chối.
