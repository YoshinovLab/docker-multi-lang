import pandas as pd
import numpy as np


def create_sample_data():
    """サンプルの販売データを作成"""
    print("Python3 Strength: データ分析ライブラリ（pandas/numpy）デモ")

    # サンプルデータ
    data = {
        'date': pd.date_range('2024-01-01', periods=100, freq='D'),
        'product': np.random.choice(['商品A', '商品B', '商品C', '商品D'], 100),
        'sales': np.random.randint(10, 200, 100),
        'price': np.random.uniform(1000, 5000, 100),
        'region': np.random.choice(['東京', '大阪', '名古屋'], 100),
        'customer_type': np.random.choice(['新規', 'リピート'], 100, p=[0.3, 0.7])
    }

    df = pd.DataFrame(data)
    df['revenue'] = df['sales'] * df['price']

    return df


def analyze_data(df):
    """データ分析を実行"""
    print("\n=== データ分析結果 ===")

    # 基本統計
    print(f"データ件数: {len(df)}")
    print(f"分析期間: {df['date'].min()} ～ {df['date'].max()}")

    # 売上統計
    total_revenue = df['revenue'].sum()
    avg_revenue = df['revenue'].mean()
    print(f"\n総売上: ¥{total_revenue:,.0f}")
    print(f"平均売上: ¥{avg_revenue:,.0f}")

    # 商品別分析
    print("\n=== 商品別売上分析 ===")
    product_analysis = df.groupby('product').agg({
        'sales': 'sum',
        'revenue': 'sum',
        'price': 'mean'
    }).round(2)

    product_analysis['avg_price'] = product_analysis['price']
    product_analysis = product_analysis.drop('price', axis=1)
    product_analysis = product_analysis.sort_values('revenue', ascending=False)

    print(product_analysis)

    # 地域別分析
    print("\n=== 地域別売上分析 ===")
    region_analysis = df.groupby(
        'region')['revenue'].sum().sort_values(ascending=False)
    print(region_analysis)

    # 顧客タイプ別分析
    print("\n=== 顧客タイプ別分析 ===")
    customer_analysis = df.groupby('customer_type').agg({
        'sales': 'sum',
        'revenue': 'sum'
    })
    customer_analysis['avg_purchase'] = customer_analysis['revenue'] / \
        customer_analysis['sales']
    print(customer_analysis.round(2))

    # 月別トレンド分析
    print("\n=== 月別売上トレンド ===")
    df['month'] = df['date'].dt.month
    monthly_trend = df.groupby('month')['revenue'].sum()
    print(monthly_trend)

    # 高度な分析: 相関分析
    print("\n=== 数値データの相関分析 ===")
    correlation_matrix = df[['sales', 'price', 'revenue']].corr()
    print(correlation_matrix.round(3))

    return df


def save_to_csv(df, filename='sample.csv'):
    """CSVファイルに保存"""
    df.to_csv(filename, index=False, encoding='utf-8-sig')
    print(f"\nデータを {filename} に保存しました")


def advanced_analysis(df):
    """高度な分析処理"""
    print("\n=== 高度な分析処理 ===")

    # パフォーマンス指標の計算
    df['sales_efficiency'] = df['revenue'] / df['sales']

    # 異常値検出（IQR法）
    Q1 = df['revenue'].quantile(0.25)
    Q3 = df['revenue'].quantile(0.75)
    IQR = Q3 - Q1
    lower_bound = Q1 - 1.5 * IQR
    upper_bound = Q3 + 1.5 * IQR

    outliers = df[(df['revenue'] < lower_bound) |
                  (df['revenue'] > upper_bound)]
    print(f"異常値検出: {len(outliers)}件の異常値を発見")

    # ランキング処理
    top_sales_days = df.nlargest(5, 'revenue')[
        ['date', 'product', 'revenue', 'region']]
    print("\n売上TOP5の日:")
    for _, row in top_sales_days.iterrows():
        print(f"  {row['date'].strftime('%Y-%m-%d')}: {row['product']} "
              f"(¥{row['revenue']:,.0f}) - {row['region']}")

    # データの変換とピボット
    pivot_table = df.pivot_table(
        values='revenue',
        index='product',
        columns='region',
        aggfunc='sum',
        fill_value=0
    )
    print("\n商品×地域 売上ピボットテーブル:")
    print(pivot_table)


def main():
    # データ作成
    df = create_sample_data()

    # CSV保存
    save_to_csv(df)

    # データ分析実行
    df = analyze_data(df)

    # 高度な分析
    advanced_analysis(df)

    print("\nPythonの強力なデータ分析ライブラリを活用した処理が完了しました！")
    print("pandas, numpy を使用して効率的なデータ処理を実現")


if __name__ == "__main__":
    main()
