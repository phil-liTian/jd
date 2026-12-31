

function  sort(nums1, nums2) {

    if ( nums1.length > nums2.length ) {
        const temp = nums1;
        nums1 = nums2;
        nums2 = temp;
    }
    console.log('nums', nums1, nums2)
    const m = nums2.length
    const n = nums1.length
    const total = m + n;

    // console.log('nums1', nums1)
    if ( total === 0 ) {
        return new Error('数组为空')
    }

    const leftSize = Math.floor((total + 1) / 2);
    let low = 0;
    let high = n;

    while (low <= high) {
        let i = Math.floor(low + (high - low) / 2);
        let j = leftSize - i;
        // console.log('i', i, j)
        const left1 = i == 0? Number.NEGATIVE_INFINITY : nums1[i - 1];
        const right1 = i == n ? Infinity : nums1[i];

        const left2 = j == 0 ? Number.NEGATIVE_INFINITY : nums2[j - 1];
        const right2 = j == m ? Infinity : nums2[j];
        console.log(' i == n',  i , j)

        console.log('left1', left1, right1, left2, right2)

        if ( left2 <= right1 && left1 <= right2 ) {
        //     符合条件
            const leftMax = Math.max(left1, left2)
            console.log('leftMax',left1, left2, leftMax)
            if ( total % 2 === 1 ) {
            //     奇数
            //     console.log('leftMax', leftMax)
                return  leftMax
            } else  {
                const rightMin = Math.min(right1, right2)
                console.log('rightMin', rightMin)
                return  (leftMax + rightMin) / 2.0
            }
        }

        if ( left1 > right2 ) {
            high = i - 1;
        } else  {
            low = i + 1
        }
    }


    throw new Error('错误')

}


// console.log(sort([1, 2], [3, 4]))
// console.log(sort([1, 3], [2]))
console.log(sort([-10,-9,-8], [1,2]))
