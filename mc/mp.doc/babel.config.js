module.exports = {
  presets: ['@vue/cli-plugin-babel/preset'],
  plugins: [
    [
      'import',
      {
        libraryName: 'vant',
        libraryDirectory: 'es',
        style: true,
      },
    ],
    [
      'prismjs',
      {
        languages: ['json', 'js', 'csharp', 'cs', 'dotnet', 'java', 'php', 'python', 'py'],
      },
    ],
  ],
}
