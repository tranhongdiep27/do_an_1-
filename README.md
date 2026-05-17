Kiến trúc tổng thể hệ thống dự đoán giá trị mua xe ứng dụng Machine Learning
+-----------------------------------------------------------------------------------+
|                                   DATASET                                         |
|-----------------------------------------------------------------------------------|
| purchasing_car_prediction.csv                                                     |
| - Gender                                                                          |
| - Age                                                                             |
| - Annual Salary                                                                   |
| - Credit Card Debt                                                                |
| - Net Worth                                                                       |
| - Car Purchase Amount                                                             |
+-----------------------------------------------------------------------------------+
                                        |
                                        v
+-----------------------------------------------------------------------------------+
|                              DATA PREPROCESSING                                   |
|-----------------------------------------------------------------------------------|
| - Missing Values Check                                                            |
| - Duplicate Data Check                                                            |
| - Encoding                                                                        |
| - StandardScaler                                                                  |
| - Feature Selection                                                               |
+-----------------------------------------------------------------------------------+
                                        |
                                        v
+-----------------------------------------------------------------------------------+
|                           MACHINE LEARNING TRAINING                               |
|-----------------------------------------------------------------------------------|
| - Linear Regression                                                               |
| - Decision Tree Regressor                                                         |
| - Random Forest Regressor                                                         |
| - Gradient Boosting Regressor                                                     |
| - SVR                                                                             |
| - XGBoost Regressor                                                               |
|-----------------------------------------------------------------------------------|
| GridSearchCV + Cross Validation                                                   |
+-----------------------------------------------------------------------------------+
                                        |
                                        v
+-----------------------------------------------------------------------------------+
|                                 SAVE MODEL                                        |
|-----------------------------------------------------------------------------------|
| - model.pkl                                                                       |
| - scaler.pkl                                                                      |
| Lưu mô hình và bộ chuẩn hóa dữ liệu                                               |
+-----------------------------------------------------------------------------------+
                                        |
                                        v
+-----------------------------------------------------------------------------------+
|                                  FASTAPI API                                      |
|-----------------------------------------------------------------------------------|
| - Nhận dữ liệu từ WinForms                                                        |
| - Tiền xử lý dữ liệu đầu vào                                                      |
| - Load model.pkl                                                                  |
| - Thực hiện dự đoán                                                               |
| - Trả kết quả prediction                                                          |
+-----------------------------------------------------------------------------------+
                                        |
                           HTTP Request / JSON Response
                                        |
                                        v
+-----------------------------------------------------------------------------------+
|                               WINFORMS APPLICATION                                |
|-----------------------------------------------------------------------------------|
| - Login System                                                                    |
| - Customer Management                                                             |
| - Prediction Form                                                                 |
| - Prediction History                                                              |
| - Display Prediction Result                                                       |
+-----------------------------------------------------------------------------------+
                                        |
                                        v
+-----------------------------------------------------------------------------------+
|                              SQL SERVER DATABASE                                  |
|-----------------------------------------------------------------------------------|
| - Users                                                                           |
| - Customers                                                                       |
| - Predictions                                                                     |
|-----------------------------------------------------------------------------------|
| Lưu thông tin khách hàng và lịch sử dự đoán                                       |
+-----------------------------------------------------------------------------------+

Hệ thống được xây dựng theo mô hình nhiều tầng nhằm đảm bảo khả năng dự đoán, quản lý dữ liệu và tương tác với người dùng một cách hiệu quả. 
Kiến trúc tổng thể của hệ thống được thiết kế theo luồng xử lý: 
Dataset → Data Preprocessing → Machine Learning Training → Save Model → FastAPI → WinForms → SQL Server.

Đầu tiên, tập dữ liệu “purchasing_car_prediction.csv” được sử dụng làm nguồn dữ liệu đầu vào cho hệ thống. 
Dữ liệu bao gồm các thông tin như giới tính, độ tuổi, thu nhập hằng năm, nợ thẻ tín dụng và giá trị tài sản ròng 
của khách hàng nhằm phục vụ cho bài toán dự đoán giá trị mua xe.

Sau khi thu thập dữ liệu, hệ thống tiến hành tiền xử lý dữ liệu bao gồm kiểm tra dữ liệu thiếu, xử lý dữ liệu trùng lặp, mã hóa dữ liệu 
và chuẩn hóa dữ liệu bằng StandardScaler nhằm đảm bảo dữ liệu đầu vào có chất lượng tốt trước khi huấn luyện mô hình.

Tiếp theo, nhiều mô hình học máy khác nhau được huấn luyện và đánh giá như Linear Regression, Random Forest, Gradient Boosting, SVR 
và XGBoost nhằm lựa chọn mô hình có hiệu suất tốt nhất. Đồng thời, hệ thống sử dụng GridSearchCV để tối ưu siêu tham số cho từng thuật toán.

Sau quá trình thực nghiệm, mô hình XGBoost cho kết quả tốt nhất và được lưu dưới dạng file model.pkl, trong khi bộ chuẩn hóa dữ liệu 
được lưu trong file scaler.pkl để phục vụ quá trình dự đoán thực tế.

Tiếp theo, hệ thống triển khai mô hình dưới dạng API bằng FastAPI. FastAPI đóng vai trò trung gian giữa giao diện người dùng 
và mô hình học máy, giúp nhận dữ liệu đầu vào, thực hiện dự đoán và trả kết quả cho ứng dụng WinForms.

Ở phía người dùng, WinForms được sử dụng để xây dựng giao diện desktop với các chức năng như đăng nhập, quản lý khách hàng, 
thực hiện dự đoán và xem lịch sử dự đoán. 

Cuối cùng, toàn bộ thông tin người dùng, dữ liệu khách hàng và lịch sử dự đoán được lưu trữ trong Microsoft SQL Server nhằm 
đảm bảo khả năng quản lý và truy xuất dữ liệu hiệu quả. 
