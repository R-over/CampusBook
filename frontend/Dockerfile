FROM node:22-alpine AS build
WORKDIR /app
COPY campusbook-web/package.json campusbook-web/package-lock.json ./
RUN npm ci --no-audit --no-fund
COPY campusbook-web/ ./
RUN npm run build

FROM nginxinc/nginx-unprivileged:stable-alpine AS final
COPY nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /app/dist/campusbook-web/browser /usr/share/nginx/html
EXPOSE 8080