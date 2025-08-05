open System
open System.IO

// F#の強み: 関数型プログラミング + パイプライン演算子

// データ型の定義
type Customer = {
    Id: int
    Name: string
    Email: string
    Orders: Order list
}
and Order = {
    Id: int
    ProductName: string
    Quantity: int
    Price: decimal
    OrderDate: DateTime
}

// 判別共用体（Discriminated Union）
type PaymentStatus =
    | Pending
    | Paid of amount: decimal * date: DateTime
    | Failed of reason: string
    | Refunded of amount: decimal * reason: string

type CustomerType =
    | Regular
    | Premium of membershipLevel: int
    | Corporate of companyName: string

// 関数の定義
let createCustomer id name email orders =
    { Id = id; Name = name; Email = email; Orders = orders }

let createOrder id productName quantity price orderDate =
    { Id = id; ProductName = productName; Quantity = quantity; Price = price; OrderDate = orderDate }

// 高階関数とパイプライン演算子を活用した処理
let analyzeCustomerData customers =
    customers
    |> List.filter (fun c -> not (List.isEmpty c.Orders))
    |> List.map (fun c -> 
        let totalSpent = 
            c.Orders 
            |> List.sumBy (fun o -> o.Price * decimal o.Quantity)
        let avgOrderValue = 
            if c.Orders.Length > 0 then totalSpent / decimal c.Orders.Length else 0m
        (c, totalSpent, avgOrderValue))
    |> List.sortByDescending (fun (_, total, _) -> total)

// パターンマッチングを活用した関数
let getCustomerType totalSpent orderCount =
    match totalSpent, orderCount with
    | t, _ when t > 100000m -> Corporate "大口取引先"
    | t, c when t > 50000m && c > 10 -> Premium 2
    | t, c when t > 20000m && c > 5 -> Premium 1
    | _ -> Regular

let getPaymentStatusDescription status =
    match status with
    | Pending -> "支払い待ち"
    | Paid (amount, date) -> sprintf "支払い済み: ¥%.0f (%s)" amount (date.ToString("yyyy-MM-dd"))
    | Failed reason -> sprintf "支払い失敗: %s" reason
    | Refunded (amount, reason) -> sprintf "返金済み: ¥%.0f (理由: %s)" amount reason

// 関数合成とカリー化
let (>>) f g x = g (f x)
let calculateDiscount rate amount = amount * (1m - rate)
let applyTax rate amount = amount * (1m + rate)

// 関数を合成して価格計算パイプラインを作成
let calculateFinalPrice = 
    calculateDiscount 0.1m >> applyTax 0.1m

// 再帰関数
let rec factorial n =
    match n with
    | 0 | 1 -> 1
    | n -> n * factorial (n - 1)

let rec fibonacci n =
    match n with
    | 0 -> 0
    | 1 -> 1
    | n -> fibonacci (n - 1) + fibonacci (n - 2)

// アクティブパターン
let (|Even|Odd|) n =
    if n % 2 = 0 then Even else Odd

let (|Large|Medium|Small|) amount =
    match amount with
    | a when a > 100000m -> Large
    | a when a > 10000m -> Medium
    | _ -> Small

// メイン処理
[<EntryPoint>]
let main argv =
    printfn "F# Strength: 関数型プログラミング + パイプライン演算子デモ"
    printfn "%s" (String.replicate 60 "=")
    
    // サンプルデータの作成
    let sampleOrders1 = [
        createOrder 1 "ノートPC" 1 89800m (DateTime(2024, 1, 15))
        createOrder 2 "マウス" 2 2980m (DateTime(2024, 2, 20))
        createOrder 3 "キーボード" 1 12800m (DateTime(2024, 3, 10))
    ]
    
    let sampleOrders2 = [
        createOrder 4 "モニター" 2 45000m (DateTime(2024, 1, 25))
        createOrder 5 "デスク" 1 25000m (DateTime(2024, 2, 15))
    ]
    
    let sampleOrders3 = [
        createOrder 6 "チェア" 1 18000m (DateTime(2024, 3, 5))
    ]
    
    let customers = [
        createCustomer 1 "田中太郎" "tanaka@example.com" sampleOrders1
        createCustomer 2 "佐藤花子" "sato@example.com" sampleOrders2
        createCustomer 3 "鈴木次郎" "suzuki@example.com" sampleOrders3
        createCustomer 4 "高橋美咲" "takahashi@example.com" []
    ]
    
    // 1. パイプライン演算子を使った顧客分析
    printfn "\n1. 顧客分析結果:"
    analyzeCustomerData customers
    |> List.iter (fun (customer, total, avg) ->
        let customerType = getCustomerType total customer.Orders.Length
        let typeDescription = 
            match customerType with
            | Regular -> "一般顧客"
            | Premium level -> sprintf "プレミアム顧客 (レベル%d)" level
            | Corporate company -> sprintf "法人顧客 (%s)" company
        
        printfn "顧客: %s" customer.Name
        printfn "  総購入額: ¥%.0f" total
        printfn "  平均注文額: ¥%.0f" avg
        printfn "  顧客タイプ: %s" typeDescription
        printfn "  注文件数: %d件" customer.Orders.Length
        printfn ""
    )
    
    // 2. 関数合成を使った価格計算
    printfn "2. 関数合成による価格計算:"
    let originalPrice = 10000m
    let finalPrice = calculateFinalPrice originalPrice
    printfn "元価格: ¥%.0f" originalPrice
    printfn "最終価格 (10%割引 + 10%税込): ¥%.0f" finalPrice
    
    // 3. パターンマッチングの活用
    printfn "\n3. パターンマッチング:"
    let paymentStatuses = [
        Pending
        Paid (50000m, DateTime(2024, 3, 15))
        Failed "カード認証エラー"
        Refunded (25000m, "商品不良")
    ]
    
    paymentStatuses
    |> List.iter (fun status ->
        printfn "  %s" (getPaymentStatusDescription status))
    
    // 4. アクティブパターン
    printfn "\n4. アクティブパターンの使用:"
    [1..10]
    |> List.iter (fun n ->
        match n with
        | Even -> printfn "%d は偶数" n
        | Odd -> printfn "%d は奇数" n
    )
    
    // 5. 高階関数と関数型スタイル
    printfn "\n5. 高階関数による集計処理:"
    let numbers = [1..20]
    
    let evenSquares = 
        numbers
        |> List.filter (fun x -> x % 2 = 0)
        |> List.map (fun x -> x * x)
    
    let sumOfEvenSquares = 
        evenSquares
        |> List.sum
    
    printfn "偶数の二乗: %A" evenSquares
    printfn "偶数の二乗の合計: %d" sumOfEvenSquares
    
    // 6. 再帰関数
    printfn "\n6. 再帰関数:"
    printfn "5! = %d" (factorial 5)
    printfn "フィボナッチ数列 (0-10): %A" [for i in 0..10 -> fibonacci i]
    
    // 7. 関数の部分適用（カリー化）
    printfn "\n7. 関数の部分適用:"
    let applyTenPercentDiscount = calculateDiscount 0.1m
    let applyEightPercentTax = applyTax 0.08m
    
    let prices = [1000m; 5000m; 10000m; 50000m]
    
    prices
    |> List.map (fun price ->
        let discounted = applyTenPercentDiscount price
        let withTax = applyEightPercentTax discounted
        (price, discounted, withTax))
    |> List.iter (fun (original, discounted, final) ->
        printfn "¥%.0f → ¥%.0f (割引後) → ¥%.0f (税込)" original discounted final)
    
    printfn "\nF#の関数型プログラミング機能により、"
    printfn "簡潔で表現力豊かなコードを実現！"
    
    0
