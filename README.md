# Flappy Bird Clone — Unity 6

Game clone Flappy Bird làm bằng Unity 6 (URP 2D), có màn hình Get Ready, độ khó tăng dần theo điểm số, và cơ chế đổi theme (biome) sau mỗi mốc điểm.

<!-- Thay bằng ảnh/gif chơi thử thật của bạn -->
![Gameplay preview](docs/gameplay.gif)

## Tính năng
- Điều khiển bằng Space / click chuột / chạm màn hình (dùng Input System package)
- Va chạm, tính điểm, Game Over, High Score lưu qua `PlayerPrefs`
- Màn hình "Get Ready" trước khi bắt đầu
- Độ khó tăng dần theo điểm số (tốc độ + mật độ chướng ngại vật)
- Đổi theme hình ảnh (Grass → Ice → Snow → Rock) mỗi 15 điểm, lặp vòng
- Animation vỗ cánh 3 frame

## Công nghệ sử dụng
- Unity 6 (Universal 2D / URP)
- C#
- Input System package
- TextMeshPro (UI)

## Cấu trúc script chính
| Script | Vai trò |
|---|---|
| `BirdController.cs` | Điều khiển bay/rơi/xoay/chết, trạng thái chờ bắt đầu |
| `PipeMover.cs` | Di chuyển & tự huỷ ống |
| `PipeSpawner.cs` | Sinh ống theo chu kỳ, biome, độ khó tăng dần theo điểm |
| `ScoreTrigger.cs` | Cộng điểm khi bay qua khe ống |
| `GameManager.cs` | Quản lý điểm số, Game Over, Restart, High Score |

## Asset
Sprite & âm thanh: bộ **Tappy Plane**, **Impact Sounds**, **UI Audio** của [Kenney](https://kenney.nl) (giấy phép CC0).

## Cách chạy thử
1. Clone repo này.
2. Mở project bằng **Unity Hub** (Unity 6000.x LTS trở lên).
3. Mở scene `Assets/Scenes/SampleScene`.
4. Bấm Play.

## Tác giả
[Điền tên/link portfolio của bạn ở đây]