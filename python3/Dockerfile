FROM python:3.10

WORKDIR /app

COPY . .

RUN pip install --no-cache-dir -r http/requirements.txt

EXPOSE 8000

CMD ["python", "--version"]
