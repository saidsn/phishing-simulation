# ---- build stage ----
FROM node:22-alpine AS build
WORKDIR /app

# Baked into the bundle at build time. The browser (running on the host) uses
# this URL to reach the management API, so it defaults to the published port.
ARG VITE_API_BASE_URL=http://localhost:3000/api
ENV VITE_API_BASE_URL=$VITE_API_BASE_URL

COPY package*.json ./
RUN npm ci

COPY . ./
RUN npm run build

# ---- runtime stage ----
FROM nginx:1.27-alpine AS runtime
COPY nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /app/dist /usr/share/nginx/html

EXPOSE 80
