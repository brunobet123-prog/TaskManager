# Build stage
FROM node:20-alpine AS build
WORKDIR /app

COPY ["frontend/package*.json", "./"]
RUN npm ci

COPY ["frontend/", "./"]

ARG VITE_API_BASE_URL=http://localhost:5180
ENV VITE_API_BASE_URL=$VITE_API_BASE_URL

RUN npm run build

# Runtime stage
FROM nginx:1.27-alpine AS runtime
WORKDIR /usr/share/nginx/html

COPY --from=build /app/dist ./
COPY ["frontend/nginx.conf", "/etc/nginx/conf.d/default.conf"]

EXPOSE 80
