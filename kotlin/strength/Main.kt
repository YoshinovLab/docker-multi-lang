data class Product(
    val id: Int,
    val name: String,
    val price: Double?,
    val category: String,
    val inStock: Boolean
)

fun main() {
    println("Kotlin Strength: 関数型プログラミング + Null安全性デモ")
    
    val products = listOf(
        Product(1, "ノートPC", 89800.0, "Electronics", true),
        Product(2, "デスク", null, "Furniture", false),
        Product(3, "マウス", 2980.0, "Electronics", true),
        Product(4, "チェア", 15800.0, "Furniture", true),
        Product(5, "キーボード", null, "Electronics", false)
    )
    
    // Null安全性とスマートキャスト
    val productsWithPrice = products.mapNotNull { product ->
        product.price?.let { price ->
            "${product.name}: ¥${String.format("%,.0f", price)}"
        }
    }
    
    println("\n価格が設定されている商品:")
    productsWithPrice.forEach { println("- $it") }
    
    // 関数型プログラミングスタイル
    val availableElectronics = products
        .filter { it.inStock }
        .filter { it.category == "Electronics" }
        .mapNotNull { product ->
            product.price?.let { price ->
                product.name to price
            }
        }
        .sortedBy { it.second }
    
    println("\n在庫ありの電子機器（価格順）:")
    availableElectronics.forEach { (name, price) ->
        println("- $name: ¥${String.format("%,.0f", price)}")
    }
    
    // 高階関数とラムダ式
    fun <T> List<T>.filterAndProcess(
        predicate: (T) -> Boolean,
        processor: (T) -> String
    ): List<String> {
        return this.filter(predicate).map(processor)
    }
    
    val expensiveItems = products.filterAndProcess(
        predicate = { it.price?.let { price -> price > 10000 } ?: false },
        processor = { "${it.name} (${it.category})" }
    )
    
    println("\n高額商品（1万円以上）:")
    expensiveItems.forEach { println("- $it") }
}
