# ---- Build stage ----
FROM node:18-alpine AS build
WORKDIR /app

COPY package.json ./
RUN npm install --legacy-peer-deps && npm install ajv@8 --legacy-peer-deps

COPY public/ public/
COPY src/ src/

# The API base URL is set at build time.
# In the Docker Compose setup Nginx proxies /api to the backend,
# so the default relative path works.
ENV REACT_APP_API_URL=/api

RUN npm run build

# ---- Production stage ----
FROM nginx:1.27-alpine AS production
WORKDIR /usr/share/nginx/html

# Remove default Nginx content.
RUN rm -rf ./*

# Copy the React build output.
COPY --from=build /app/build .

# Custom Nginx config that proxies /api to the backend container.
COPY nginx.conf /etc/nginx/conf.d/default.conf

EXPOSE 80

CMD ["nginx", "-g", "daemon off;"]
