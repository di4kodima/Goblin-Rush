// const Iterator = {
//   a: [1, 2, 3, 4, 5, 6],
//   i: 0,

//   *[Symbol.iterator]() {
//     while (true) {
//       yield 1;
//     }
//   },

//   next() {
//     return this.a[this.i]
//   }
// }
// a - string : [lenght, null]
// a - number : [null, number * 2]
// a & b - string & number : [length, number * 2]