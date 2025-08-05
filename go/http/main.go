package main

import (
	"fmt"
	"log"
	"net/http"
)

func helloHandler(w http.ResponseWriter, r *http.Request) {
	fmt.Fprintf(w, "Hello, World from Go HTTP Server!")
}

func main() {
	http.HandleFunc("/", helloHandler)
	fmt.Println("Go HTTP Server starting on :8080")
	log.Fatal(http.ListenAndServe(":8080", nil))
}
