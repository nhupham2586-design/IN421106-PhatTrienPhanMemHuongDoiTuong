# Chương 6 — ShopOnline: Testing & DevOps

![CI](https://github.com/nhupham2586-design/IN421106-PhatTrienPhanMemHuongDoiTuong/actions/workflows/ci.yml/badge.svg)

Bài tập cuối Chương 6 môn **IN4211**. Đề bài: `IN4211-ch06-testing-devops.pdf`.
Phát triển tiếp **ShopOnline** từ Ch01→Ch02→Ch03→Ch04→Ch05. Nhánh `Chương-6` tách từ `main`; PR #1–#5 giữ nguyên.

## 1. Rubric

| Nhiệm vụ | Điểm | Kết quả |
|----------|------|---------|
| Unit test ≥10, Moq, coverage ≥50% | 25 | 24 unit test, **68.6% line-rate** |
| Integration test 3 endpoint 200/201/404 | 15 | 5 test `WebApplicationFactory` (`/healthz` 200, POST 201, GET missing 404, 401, login sai 401) |
| Dockerfile multi-stage, image <200 MB | 15 | `src/ShopOnline.Ch06.API/Dockerfile` (SDK build → aspnet runtime) |
| Compose: `.env`, healthcheck, api+postgres | 15 | `docker-compose.yml`, `.env.example`, `depends_on: service_healthy` |
| GitHub Actions build→test→push image + badge | 20 | `.github/workflows/ci.yml` (2 job) + badge ở đầu README |
| PR + Conventional Commits | 10 | nhánh riêng, commit `type(scope): subject`, PR mô tả đủ ý |

**Tổng: 29 test (24 unit + 5 integration), 0 fail.**

### Cấu trúc mới so với Ch05

```text
coverlet.runsettings                       # loại Migration khỏi coverage
.env.example  .dockerignore                # secret/ignore cho Docker
docker-compose.yml                         # api + postgres + healthcheck
.github/workflows/ci.yml                   # build → test → push ghcr.io
src/ShopOnline.Ch06.API/Dockerfile         # multi-stage
docs/ch06/{01-testing.md,02-devops.md,...}
src/ShopOnline.Ch06.Tests/ApiIntegrationTests.cs
```

## 2. Chạy

```powershell
dotnet build ShopOnline.Ch06.slnx
dotnet test  ShopOnline.Ch06.slnx
dotnet test  ShopOnline.Ch06.slnx --settings coverlet.runsettings `
  --collect:"XPlat Code Coverage" --results-directory ./coverage
dotnet run --project src/ShopOnline.Ch06.API --launch-profile http
```

Swagger: **http://localhost:5008/swagger**, health check: **http://localhost:5008/healthz**.
Với Docker (máy có Docker): `cp .env.example .env` → `docker compose up -d --build` → `curl http://localhost:8080/healthz`.

![dotnet test](docs/ch06/dotnet-test.png)
![coverage](docs/ch06/coverage.png)

Chi tiết: [`docs/ch06/01-testing.md`](docs/ch06/01-testing.md), [`docs/ch06/02-devops.md`](docs/ch06/02-devops.md).

## 3. Git

Nhánh `Chương-6`, commit Conventional Commits, `git rebase origin/main`, push, mở PR tiêu đề **"Chương 6"** về `main`, mô tả what/why/how-to-test. Giữ PR mở chờ review; PR #1–#5 giữ nguyên.

> Git không cho dấu cách trong tên nhánh nên dùng `Chương-6`; tiêu đề PR là `Chương 6`.
