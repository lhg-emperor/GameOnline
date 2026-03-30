# TEST CASE DETAILS - GAMEONLINE

## Test Case Information Header
| Trường | Nội dung |
|--------|---------|
| Project Name | GameOnline |
| Test Case Author | [MSSV] |
| Test Case Reviewer | Lã Ngọc Quang |
| Test Case Version | 1.0 |
| Test Execution Date | [Ngày test] |

---

## Test Case 1: GL-01

| Trường | Nội dung |
|--------|---------|
| **Test Case ID** | GL-01 |
| **Feature** | Gameplay Logic |
| **Priority** | High |
| **Description** | Spawn local player khi vào session |
| **Test Objective** | Xác minh player được spawn tại vị trí mặc định và có thể điều khiển |
| **Preconditions** | - Scene SampleScene đang mở<br>- Play mode bật<br>- Fusion Runner có sẵn |
| **Test Steps** | 1. Nhấn Play button trong Unity<br>2. Đợi game initialize<br>3. Quan sát Scene view |
| **Input Data** | Vào Play mode + tham gia session local |
| **Expected Result** | - Player capsule xuất hiện trong scene<br>- Có thể thấy player ở vị trí (0.35, 0.91, 0.35)<br>- Console không có lỗi |
| **Actual Result** | [Điền kết quả bạn thấy sau khi test] |
| **Test Environment** | Windows 10, Unity 2022.x, SampleScene.unity |
| **Execution Status** | [Pass / Fail] |
| **Bug Severity** | N/A |
| **Bug Priority** | N/A |
| **Attachment** | [Chụp màn hình Scene view cho thấy player] |
| **Notes** | Xem Scene view để quan sát spawn |

---

## Test Case 2: GL-02

| Trường | Nội dung |
|--------|---------|
| **Test Case ID** | GL-02 |
| **Feature** | Gameplay Logic |
| **Priority** | High |
| **Description** | Di chuyển nhân vật bằng WASD/Arrow |
| **Test Objective** | Xác minh player di chuyển theo đúng hướng input |
| **Preconditions** | - Player đã spawn xong<br>- HasInputAuthority = true (local player) |
| **Test Steps** | 1. Nhấn phím W (hoặc Arrow Up)<br>2. Quan sát player di chuyển<br>3. Lặp lại với A, S, D<br>4. Kết hợp 2 phím, ví dụ W+A |
| **Input Data** | Bấm W, A, S, D hoặc Arrow keys |
| **Expected Result** | - W: player di chuyển về phía camera forward<br>- A: player di chuyển sang trái<br>- S: player di chuyển về phía sau<br>- D: player di chuyển sang phải<br>- Kết hợp phím: di chuyển đường chéo |
| **Actual Result** | - W: player di chuyển về phía camera forward ✓<br>- A: player di chuyển sang trái ✓<br>- S: player di chuyển về phía sau ✓<br>- D: player di chuyển sang phải ✓<br>- Kết hợp phím (W+A): di chuyển đường chéo ✓ |
| **Test Environment** | Windows 10, Unity 2022.x, SampleScene.unity |
| **Execution Status** | Pass |
| **Bug Severity** | N/A |
| **Bug Priority** | N/A |
| **Attachment** | [Video hoặc ảnh chứng minh di chuyển] |
| **Notes** | Cần có HasInputAuthority để test được |

---

## Test Case 3: GL-03

| Trường | Nội dung |
|--------|---------|
| **Test Case ID** | GL-03 |
| **Feature** | Gameplay Logic |
| **Priority** | High |
| **Description** | Nhảy nhân vật bằng Space khi đang trên mặt đất |
| **Test Objective** | Xác minh player nhảy lên và rơi xuống bình thường |
| **Preconditions** | - Player đã spawn<br>- Player đang đứng trên mặt đất (grounded = true)<br>- HasInputAuthority = true |
| **Test Steps** | 1. Đảm bảo player standing<br>2. Nhấn Space một lần<br>3. Quan sát player nhảy lên<br>4. Quan sát player rơi xuống<br>5. Kiểm tra player không bị kẹt giữa không trung |
| **Input Data** | Bấm Space |
| **Expected Result** | - Player nhảy lên ngay lập tức<br>- Player rơi xuống mặt đất sau vài giây<br>- Không có lỗi physics/collision<br>- Có thể nhảy liên tiếp |
| **Actual Result** | [Ghi lại hành vi nhảy thực tế] |
| **Test Environment** | Windows 10, Unity 2022.x, SampleScene.unity |
| **Execution Status** | [Pass / Fail] |
| **Bug Severity** | N/A |
| **Bug Priority** | N/A |
| **Attachment** | [Video hoặc ảnh minh họa nhảy] |
| **Notes** | Kiểm tra CharacterController.isGrounded trước khi nhảy |

---

## Test Case 4: UI-01

| Trường | Nội dung |
|--------|---------|
| **Test Case ID** | UI-01 |
| **Feature** | UI Chat |
| **Priority** | Medium |
| **Description** | Gửi tin nhắn bằng nút Send |
| **Test Objective** | Xác minh tin nhắn được gửi, hiển thị, và input được xóa |
| **Preconditions** | - UI Chat Canvas đã được gắn vào scene<br>- Chat script có inputField, messagePrefab, Content<br>- sendWithEnter = false (để test nút Send riêng) |
| **Test Steps** | 1. Tìm Input Field Chat trong scene<br>2. Click vào Input Field<br>3. Nhập text "Hello World"<br>4. Click nút Send<br>5. Quan sát message list |
| **Input Data** | Text: "Hello World" + Click Send button |
| **Expected Result** | - Tin nhắn "[Me] Hello World" hiển thị trong message list<br>- Input Field được clear (trở rỗng)<br>- Input Field vẫn focus |
| **Actual Result** | [Ghi lại kết quả hiển thị tin nhắn] |
| **Test Environment** | Windows 10, Unity 2022.x, SampleScene.unity |
| **Execution Status** | [Pass / Fail] |
| **Bug Severity** | N/A |
| **Bug Priority** | N/A |
| **Attachment** | [Chụp màn hình UI Chat sau khi gửi] |
| **Notes** | Nếu Canvas chưa trong scene, cần thêm Canvas + UI layout |

---

## Test Case 5: UI-02

| Trường | Nội dung |
|--------|---------|
| **Test Case ID** | UI-02 |
| **Feature** | UI Chat |
| **Priority** | Medium |
| **Description** | Gửi tin nhắn bằng phím Enter (sendWithEnter = true) |
| **Test Objective** | Xác minh Enter key kích hoạt gửi tin nhắn |
| **Preconditions** | - Chat script có sendWithEnter = true<br>- Input Field trong scene<br>- Input Field focus |
| **Test Steps** | 1. Click vào Input Field để focus<br>2. Nhập text "Test Enter"<br>3. Nhấn phím Enter (Return)<br>4. Quan sát tin nhắn gửi |
| **Input Data** | Text: "Test Enter" + Press Enter/Return key |
| **Expected Result** | - Tin nhắn "[Me] Test Enter" hiển thị<br>- Input Field được clear<br>- Input Field vẫn focus và sẵn sàng nhập mới |
| **Actual Result** | [Ghi lại tình trạng after Enter press] |
| **Test Environment** | Windows 10, Unity 2022.x, SampleScene.unity |
| **Execution Status** | [Pass / Fail] |
| **Bug Severity** | N/A |
| **Bug Priority** | N/A |
| **Attachment** | [Video Enter key hoặc ảnh kết quả] |
| **Notes** | Cần bật sendWithEnter trong Inspector trước test |

---

## Test Case 6: UI-03

| Trường | Nội dung |
|--------|---------|
| **Test Case ID** | UI-03 |
| **Feature** | UI Chat |
| **Priority** | Low |
| **Description** | Giới hạn số lượng tin nhắn hiển thị (maxMessages) |
| **Test Objective** | Xác minh tin nhắn cũ được xóa khi vượt maxMessages |
| **Preconditions** | - maxMessages set = 5 (hoặc giá trị nhỏ để test dễ)<br>- Chat Canvas đầy đủ |
| **Test Steps** | 1. Set maxMessages = 5 trong Inspector<br>2. Gửi 3 tin nhắn: "Msg1", "Msg2", "Msg3"<br>3. Gửi tiếp 4 tin nhắn: "Msg4", "Msg5", "Msg6", "Msg7"<br>4. Quan sát xem có đúng 5 message<br>5. Kiểm tra Msg1, Msg2, Msg3 còn hay đã xóa |
| **Input Data** | Gửi 7 tin nhắn liên tiếp (maxMessages = 5) |
| **Expected Result** | - Trong content transform có đúng 5 message item<br>- Tin nhắn cũ nhất (Msg1, Msg2, Msg3) bị xóa (destroy)<br>- Chỉ giữ lại Msg4, Msg5, Msg6, Msg7 + 1 tin mới |
| **Actual Result** | [Ghi lại số lượng message hiển thị] |
| **Test Environment** | Windows 10, Unity 2022.x, SampleScene.unity |
| **Execution Status** | [Pass / Fail] |
| **Bug Severity** | N/A |
| **Bug Priority** | N/A |
| **Attachment** | [Ảnh content list sau khi gửi >maxMessages] |
| **Notes** | Set maxMessages = 5 trước test để dễ quan sát |

---

## Test Case 7: CAM-01

| Trường | Nội dung |
|--------|---------|
| **Test Case ID** | CAM-01 |
| **Feature** | FPS Camera |
| **Priority** | High |
| **Description** | Trước spawn, con trỏ chuột không bị khóa |
| **Test Objective** | Xác minh chuột còn hiển thị và di chuyển bình thường trước khi player spawn |
| **Preconditions** | - Vừa nhấn Play, chưa có player spawn<br>- Scene trong trạng thái có CameraFollow script |
| **Test Steps** | 1. Nhấn Play button<br>2. Trước khi player xuất hiện (trong vài frame đầu)<br>3. Quan sát con trỏ chuột<br>4. Thử di chuyển chuột<br>5. Thử click trong Game view |
| **Input Data** | Di chuyển chuột, click trong Game view |
| **Expected Result** | - Con trỏ chuột hiển thị bình thường (visible)<br>- Chuột di chuyển tự do, không bị lock<br>- Có thể click button hoặc UI |
| **Actual Result** | [Ghi tình trạng con trỏ trước spawn] |
| **Test Environment** | Windows 10, Unity 2022.x, SampleScene.unity |
| **Execution Status** | [Pass / Fail] |
| **Bug Severity** | N/A |
| **Bug Priority** | N/A |
| **Attachment** | [Ảnh game view với con trỏ hiển thị] |
| **Notes** | Quan sát ngay khi Play, chưa Enter scene đầy đủ |

---

## Test Case 8: CAM-02

| Trường | Nội dung |
|--------|---------|
| **Test Case ID** | CAM-02 |
| **Feature** | FPS Camera |
| **Priority** | High |
| **Description** | Sau spawn, camera khóa chuột và xoay theo chuột |
| **Test Objective** | Xác minh camera follow player và khóa chuột sau spawn |
| **Preconditions** | - Player đã spawn xong (đã gọi AssignCamera)<br>- lockCursorOnStart = true trong CameraFollow |
| **Test Steps** | 1. Đợi player spawn<br>2. Di chuyển chuột (left-right, up-down)<br>3. Quan sát camera xoay<br>4. Kiểm tra con trỏ chuột (hidden)<br>5. Thử click Game view |
| **Input Data** | Di chuyển chuột sau spawn |
| **Expected Result** | - Camera xoay theo chuột (yaw/pitch)<br>- Con trỏ chuột bị ẩn (visible = false)<br>- Chuột bị lock vào giữa màn hình<br>- Player body xoay Y theo yaw |
| **Actual Result** | [Ghi lại hành vi camera sau spawn] |
| **Test Environment** | Windows 10, Unity 2022.x, SampleScene.unity |
| **Execution Status** | [Pass / Fail] |
| **Bug Severity** | N/A |
| **Bug Priority** | N/A |
| **Attachment** | [Video hoặc ảnh camera rotation] |
| **Notes** | Cần AssignCamera được gọi từ PlayerSpawn |

---

## Test Case 9: CAM-03

| Trường | Nội dung |
|--------|---------|
| **Test Case ID** | CAM-03 |
| **Feature** | FPS Camera |
| **Priority** | High |
| **Description** | Toggle chuột bằng phím Esc (Lock ↔ Unlock) |
| **Test Objective** | Xác minh Esc bật/tắt khóa chuột |
| **Preconditions** | - Player đã spawn<br>- Camera đang hoạt động (locked)<br>- Lần đầu: chuột đang bị lock |
| **Test Steps** | 1. Sau spawn, chuột bị lock<br>2. Nhấn Esc lần 1<br>3. Quan sát con trỏ hiển thị + chuột unlock<br>4. Di chuyển chuột để test<br>5. Nhấn Esc lần 2<br>6. Quan sát con trỏ ẩn + chuột lock lại |
| **Input Data** | Press Esc key 2 lần liên tiếp |
| **Expected Result** | - Lần 1 Esc: Con trỏ visible, chuột unlock (có thể click UI)<br>- Lần 2 Esc: Con trỏ hidden, chuột lock, di chuyển camera lại |
| **Actual Result** | [Ghi lại toggle state sau mỗi Esc press] |
| **Test Environment** | Windows 10, Unity 2022.x, SampleScene.unity |
| **Execution Status** | [Pass / Fail] |
| **Bug Severity** | N/A |
| **Bug Priority** | N/A |
| **Attachment** | [Video toggle Esc hoặc ảnh 2 state] |
| **Notes** | Tính năng này trong CameraFollow.HandleCursorToggle() |

---

## Summary
- **Total Test Cases:** 9
- **Passed:** ___
- **Failed:** ___
- **Not Run:** ___
- **Pass Rate:** ___%
