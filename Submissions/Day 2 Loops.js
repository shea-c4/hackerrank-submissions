

/*
 * Complete the vowelsAndConsonants function.
 * Print your output using 'console.log()'.
 */
function vowelsAndConsonants(s) {
    for (let ch of s) {
        switch(ch) {
            case "a":
            case "e":
            case "i":
            case "o":
            case "u":
                console.log(ch);
                break;
        }
    }
    
    for (let ch of s) {
        switch(ch) {
            case "a":
            case "e":
            case "i":
            case "o":
            case "u":
                break;
            default:
                console.log(ch);
        }    
    }
}

