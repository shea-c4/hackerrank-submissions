

/*
 * Complete the reverseString function
 * Use console.log() to print to stdout.
 */
function reverseString(s) {
    try {
        let arr = s.split("");
        arr.reverse();
        let rs = arr.join("");
        console.log(rs);
    } catch (e) {
        console.log(e.message);
        console.log(s);
    }
}

