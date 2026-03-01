# build
FROM node:18-alpine AS build
WORKDIR /app

COPY package.json ./
RUN npm install --legacy-peer-deps && npm install ajv@8 --legacy-peer-deps

COPY public/ public/
COPY src/ src/

ENV REACT_APP_API_URL=/api

RUN npm run build

# serve with nginx
FROM nginx:1.27-alpine AS production
WORKDIR /usr/share/nginx/html

RUN rm -rf ./*

COPY --from=build /app/build .

COPY nginx.conf /etc/nginx/conf.d/default.conf

EXPOSE 80

CMD ["nginx", "-g", "daemon off;"]
