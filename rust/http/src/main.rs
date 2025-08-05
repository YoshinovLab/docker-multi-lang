use warp::Filter;

#[tokio::main]
async fn main() {
    let hello = warp::path::end()
        .map(|| "Hello, World from Rust HTTP Server!");

    println!("Rust HTTP Server starting on :3000");
    warp::serve(hello)
        .run(([0, 0, 0, 0], 3000))
        .await;
}
