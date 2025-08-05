import macros, strutils, sequtils, tables

# Nimの強み: 強力なマクロシステムによるメタプログラミング

# 1. シンプルなマクロ例
macro benchmark(body: untyped): untyped =
  # ベンチマーク計測マクロ
  result = quote do:
    let start = cpuTime()
    `body`
    let elapsed = cpuTime() - start
    echo "実行時間: ", elapsed, " 秒"

# 2. より高度なマクロ - DSL作成
macro defineStruct(name: untyped, fields: untyped): untyped =
  # 構造体定義用のマクロ
  result = newStmtList()
  
  var typeDef = nnkTypeSection.newTree(
    nnkTypeDef.newTree(
      name,
      newEmptyNode(),
      nnkObjectTy.newTree(
        newEmptyNode(),
        newEmptyNode(),
        nnkRecList.newTree()
      )
    )
  )
  
  let recList = typeDef[0][2][2]
  
  for field in fields:
    if field.kind == nnkCall and field.len == 2:
      let fieldName = field[0]
      let fieldType = field[1]
      recList.add(nnkIdentDefs.newTree(fieldName, fieldType, newEmptyNode()))
  
  result.add(typeDef)

# 3. コンパイル時計算マクロ
macro computeAtCompileTime(expr: untyped): untyped =
  # コンパイル時に計算を実行
  let value = expr.intVal * 2 + 10
  result = newLit(value)

# 4. テンプレート - コード生成
template createGetter(typeName: untyped, fieldName: untyped, fieldType: untyped): untyped =
  proc `get fieldName`*(obj: typeName): fieldType =
    result = obj.fieldName

template createSetter(typeName: untyped, fieldName: untyped, fieldType: untyped): untyped =
  proc `set fieldName`*(obj: var typeName, value: fieldType) =
    obj.fieldName = value

# DSLを使った構造体定義
defineStruct(Person):
  name(string)
  age(int)
  email(string)

# ゲッター/セッター自動生成
createGetter(Person, name, string)
createGetter(Person, age, int)
createSetter(Person, name, string)
createSetter(Person, age, int)

# 5. 高階マクロ - 関数変換
macro logFunction(procDef: untyped): untyped =
  # 関数呼び出しをログ出力付きに変換
  let procName = procDef.name
  let originalBody = procDef.body
  
  let newBody = quote do:
    echo "関数 ", `procName`, " を実行開始"
    let result = block:
      `originalBody`
    echo "関数 ", `procName`, " を実行完了"
    result
  
  procDef.body = newBody
  result = procDef

# ログ付き関数の定義
proc calculateSum(a, b: int): int {.logFunction.} =
  result = a + b

# 6. コード生成マクロ
macro generateMathOps(): untyped =
  result = newStmtList()
  
  let operations = ["add", "sub", "mul", "div"]
  let symbols = ["+", "-", "*", "/"]
  
  for i, op in operations:
    let procName = ident(op)
    let symbol = symbols[i]
    
    let procDef = quote do:
      proc `procName`(a, b: int): int =
        echo "実行中: ", a, " ", `symbol`, " ", b
        when `symbol` == "+":
          result = a + b
        elif `symbol` == "-":
          result = a - b
        elif `symbol` == "*":
          result = a * b
        elif `symbol` == "/":
          if b != 0:
            result = a div b
          else:
            echo "ゼロ除算エラー"
            result = 0
    
    result.add(procDef)

# 数学演算関数群を生成
generateMathOps()

# メイン処理
proc main() =
  echo "Nim Strength: メタプログラミング + マクロシステム デモ"
  echo "=" .repeat(50)
  
  # 1. 構造体作成とアクセス
  echo "\n1. DSLで作成された構造体の使用:"
  var person = Person(name: "田中太郎", age: 30, email: "tanaka@example.com")
  echo "名前: ", person.getName()
  echo "年齢: ", person.getAge()
  
  person.setName("田中花子")
  echo "変更後の名前: ", person.getName()
  
  # 2. ベンチマークマクロ
  echo "\n2. ベンチマークマクロのテスト:"
  benchmark:
    var sum = 0
    for i in 1..1000000:
      sum += i
    echo "1から1,000,000までの合計: ", sum
  
  # 3. コンパイル時計算
  echo "\n3. コンパイル時計算:"
  const computed = computeAtCompileTime(15)  # (15 * 2) + 10 = 40
  echo "コンパイル時に計算された値: ", computed
  
  # 4. ログ付き関数
  echo "\n4. ログ付き関数の実行:"
  let sumResult = calculateSum(10, 20)
  echo "合計結果: ", sumResult
  
  # 5. 生成された数学演算関数
  echo "\n5. 自動生成された数学演算関数:"
  echo "加算: ", add(15, 25)
  echo "減算: ", sub(50, 30)
  echo "乗算: ", mul(7, 8)
  echo "除算: ", `div`(100, 4)
  
  # 6. Nimの他の特徴
  echo "\n6. Nimの柔軟な構文:"
  
  # 関数型プログラミングスタイル
  let numbers = @[1, 2, 3, 4, 5, 6, 7, 8, 9, 10]
  let evenSquares = numbers
    .filter(proc(x: int): bool = x mod 2 == 0)
    .map(proc(x: int): int = x * x)
  
  echo "偶数の二乗: ", evenSquares
  
  # パイプライン演算子の使用
  let result = 10 |> (proc(x: int): int = x * 2) |> (proc(x: int): int = x + 5)
  echo "パイプライン処理結果: ", result
  
  echo "\nNimの強力なメタプログラミング機能により、"
  echo "コンパイル時コード生成と実行時効率を両立！"

when isMainModule:
  main()
