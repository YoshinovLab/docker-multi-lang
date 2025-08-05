package main

import (
	"fmt"
	"sync"
	"time"
)

func worker(id int, jobs <-chan int, results chan<- int, wg *sync.WaitGroup) {
	defer wg.Done()
	for j := range jobs {
		fmt.Printf("Worker %d processing job %d\n", id, j)
		time.Sleep(time.Millisecond * 100) // 作業をシミュレート
		results <- j * 2
	}
}

func main() {
	fmt.Println("Go Strength: Goroutines並行処理デモ")

	const numJobs = 10
	const numWorkers = 3

	jobs := make(chan int, numJobs)
	results := make(chan int, numJobs)
	var wg sync.WaitGroup

	// ワーカーを起動
	for w := 1; w <= numWorkers; w++ {
		wg.Add(1)
		go worker(w, jobs, results, &wg)
	}

	// ジョブを送信
	for j := 1; j <= numJobs; j++ {
		jobs <- j
	}
	close(jobs)

	// 結果を収集
	go func() {
		wg.Wait()
		close(results)
	}()

	// 結果を表示
	for r := range results {
		fmt.Printf("Result: %d\n", r)
	}

	fmt.Println("すべてのゴルーチンが完了しました！")
}
