from fastapi import FastAPI
import uvicorn

app = FastAPI()


@app.get("/")
async def read_root():
    return {"message": "Hello, World from Python3 FastAPI HTTP Server!"}

if __name__ == "__main__":
    print("Python3 FastAPI HTTP Server starting on :8000")
    uvicorn.run(app, host="0.0.0.0", port=8000)
