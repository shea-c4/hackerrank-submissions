

/**
*   Return the second largest number in the array.
*   @param {Number[]} nums - An array of numbers.
*   @return {Number} The second largest number in the array.
**/
function getSecondLargest(nums) {
    // Complete the function
    let sorted = nums.sort((x,y) => Number(x) > Number(y));
    
    let max = sorted[sorted.length - 1];
    for (let i=sorted.length - 1; i >= 0; i--) {
        if (nums[i] < max) {
            return nums[i];
        }
    }
}

