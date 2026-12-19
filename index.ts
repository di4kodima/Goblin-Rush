const timeout = (delay: number) =>
  new Promise((resolve) => setTimeout(resolve, delay))

async function main() {
  console.log(123)
  await timeout(3000)
  console.log(232)
  await timeout(1000)
  console.log(15515)

  setTimeout(() => console.log(123), 1000)
}

main()
