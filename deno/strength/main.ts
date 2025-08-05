interface User {
  id: number;
  name: string;
  email: string;
  isActive: boolean;
}

const sampleData: User[] = [
  { id: 1, name: "田中太郎", email: "tanaka@example.com", isActive: true },
  { id: 2, name: "佐藤花子", email: "sato@example.com", isActive: false },
  { id: 3, name: "鈴木次郎", email: "suzuki@example.com", isActive: true },
];

// JSONファイルに書き込み
await Deno.writeTextFile("./sample.json", JSON.stringify(sampleData, null, 2));

// JSONファイルから読み込み
const jsonData = await Deno.readTextFile("./sample.json");
const users: User[] = JSON.parse(jsonData);

// TypeScriptの型安全性を活用したデータ処理
const activeUsers = users
  .filter((user: User) => user.isActive)
  .map((user: User) => ({
    name: user.name,
    email: user.email,
  }));

console.log("Deno Strength: TypeScript型安全性 + WebAPI デモ");
console.log("アクティブユーザー:");
activeUsers.forEach(user => {
  console.log(`- ${user.name} (${user.email})`);
});

// Fetch APIを使った外部API呼び出し（デモ）
try {
  const response = await fetch("https://api.github.com/users/denoland");
  const githubUser = await response.json();
  console.log(`\nGitHub API呼び出し成功: ${githubUser.name}`);
} catch (error) {
  console.log("GitHub API呼び出しに失敗しました（ネットワークエラーの可能性）");
}
