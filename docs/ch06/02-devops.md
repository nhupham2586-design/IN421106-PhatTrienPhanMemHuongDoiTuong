# Bài tập Ch06 — Docker & CI/CD

## 1. Dockerfile multi-stage

`src/ShopOnline.Ch06.API/Dockerfile`:

- **Stage build**: `mcr.microsoft.com/dotnet/sdk:10.0-alpine`, copy `.csproj` trước → `dotnet restore` (được Docker cache), copy code → `dotnet publish -c Release`.
- **Stage runtime**: `mcr.microsoft.com/dotnet/aspnet:10.0-alpine`, chỉ copy kết quả publish, `EXPOSE 8080`, `ASPNETCORE_URLS=http://+:8080`.
- Image cuối **không có SDK** → nhỏ hơn 200 MB, ít lỗ hổng hơn. `.dockerignore` loại `bin/obj/.git/coverage/.env`.

## 2. Docker Compose (dev)

`docker-compose.yml` gồm 2 service:

| Service | Vai trò | Cấu hình |
|---------|---------|----------|
| `api` | build từ Dockerfile | `ports 8080:8080`, `env_file .env`, DB `Host=postgres`, `depends_on postgres: service_healthy`, healthcheck `wget /healthz` |
| `postgres` | `postgres:16-alpine` | DB `shoponline`, password từ `${DB_PASSWORD}`, volume `postgres_data`, healthcheck `pg_isready` |

- API tìm DB bằng **tên service** `postgres` trong mạng nội bộ Compose.
- Mật khẩu/secret nằm ở **`.env`** (đã trong `.gitignore`); commit `.env.example` để người khác biết điền gì.
- Đường dẫn health check: `GET /healthz` → `200` (đã có integration test).

```bash
cp .env.example .env
docker compose up -d --build
docker compose ps                 # api và postgres healthy
curl http://localhost:8080/healthz
docker compose down
```

> Máy hiện tại không có Docker Desktop nên mình không build image thật; file cấu hình đã được chuẩn bị đầy đủ để chạy nơi có Docker.

## 3. GitHub Actions

`.github/workflows/ci.yml` — trigger `push`/`pull_request` vào `main`:

1. **Job `build-test`** (ubuntu-latest): `checkout@v4` → `setup-dotnet@v4` (10.0.x) → `restore` → `build -c Release` → `test` với coverlet + `upload-artifact@v4` lưu `coverage.cobertura.xml`.
2. **Job `push-image`**: `needs: build-test`, `if: push && ref == refs/heads/main` (PR thì bỏ qua), `permissions: packages: write` → `docker/login-action@v3` vào `ghcr.io` bằng `secrets.GITHUB_TOKEN` → `docker/build-push-action@v6` đẩy 2 tag `latest` và `github.sha`.

Test fail → job đỏ → job push image không chạy.

Kéo image:

```bash
docker pull ghcr.io/OWNER/shoponline-api:latest
docker run -p 8080:8080 ghcr.io/OWNER/shoponline-api:latest
```

Badge CI trong README:

```markdown
![CI](https://github.com/nhupham2586-design/IN421106-PhatTrienPhanMemHuongDoiTuong/actions/workflows/ci.yml/badge.svg)
```

Badge sẽ chuyển xanh sau khi PR được merge vào `main` và workflow chạy lần đầu.
