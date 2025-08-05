use std::collections::HashMap;
use std::sync::{Arc, Mutex};
use std::thread;
use std::time::{Duration, Instant};

#[derive(Debug, Clone)]
struct FileInfo {
    name: String,
    size: u64,
    content: String,
}

fn simulate_file_processing(file_info: &FileInfo) -> ProcessedFile {
    // ファイル処理をシミュレート
    thread::sleep(Duration::from_millis(10));
    
    ProcessedFile {
        original_name: file_info.name.clone(),
        processed_size: file_info.size,
        word_count: file_info.content.split_whitespace().count(),
        char_count: file_info.content.len(),
        lines: file_info.content.lines().count(),
    }
}

#[derive(Debug)]
struct ProcessedFile {
    original_name: String,
    processed_size: u64,
    word_count: usize,
    char_count: usize,
    lines: usize,
}

fn main() {
    println!("Rust Strength: 所有権システム + 高パフォーマンス並行処理デモ");
    
    // サンプルファイルデータ
    let files = vec![
        FileInfo {
            name: "document1.txt".to_string(),
            size: 1024,
            content: "Hello world\nThis is a sample document\nWith multiple lines".to_string(),
        },
        FileInfo {
            name: "document2.txt".to_string(), 
            size: 2048,
            content: "Another document\nWith different content\nAnd more text\nFor testing purposes".to_string(),
        },
        FileInfo {
            name: "document3.txt".to_string(),
            size: 512,
            content: "Short document\nMinimal content".to_string(),
        },
        FileInfo {
            name: "document4.txt".to_string(),
            size: 4096,
            content: "Large document with extensive content\nMultiple paragraphs\nLots of words and sentences\nFor comprehensive testing\nOf the file processing system".to_string(),
        },
    ];
    
    let start_time = Instant::now();
    
    // 並行処理でファイルを処理
    let results = Arc::new(Mutex::new(HashMap::new()));
    let mut handles = vec![];
    
    for (i, file) in files.into_iter().enumerate() {
        let results_clone = Arc::clone(&results);
        
        let handle = thread::spawn(move || {
            println!("スレッド {} でファイル '{}' を処理中...", i, file.name);
            let processed = simulate_file_processing(&file);
            
            let mut results_guard = results_clone.lock().unwrap();
            results_guard.insert(i, processed);
        });
        
        handles.push(handle);
    }
    
    // すべてのスレッドの完了を待機
    for handle in handles {
        handle.join().unwrap();
    }
    
    let processing_time = start_time.elapsed();
    
    // 結果を表示
    let results_guard = results.lock().unwrap();
    println!("\n=== 処理結果 ===");
    
    let mut total_words = 0;
    let mut total_chars = 0;
    let mut total_lines = 0;
    
    for (_, processed_file) in results_guard.iter() {
        println!("ファイル: {}", processed_file.original_name);
        println!("  サイズ: {} bytes", processed_file.processed_size);
        println!("  単語数: {}", processed_file.word_count);
        println!("  文字数: {}", processed_file.char_count);
        println!("  行数: {}", processed_file.lines);
        println!();
        
        total_words += processed_file.word_count;
        total_chars += processed_file.char_count;
        total_lines += processed_file.lines;
    }
    
    println!("=== 統計情報 ===");
    println!("総単語数: {}", total_words);
    println!("総文字数: {}", total_chars);
    println!("総行数: {}", total_lines);
    println!("処理時間: {:?}", processing_time);
    println!("並行処理により高速で安全なファイル処理が実現されました！");
}
