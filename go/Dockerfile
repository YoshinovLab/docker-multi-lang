FROM golang:1.22.3-alpine

WORKDIR /app

RUN apk add --no-cache git

COPY . .

EXPOSE 8080

CMD ["go", "version"]
