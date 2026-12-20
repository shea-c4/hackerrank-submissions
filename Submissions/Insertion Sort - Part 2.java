import java.io.*;
import java.math.*;
import java.security.*;
import java.text.*;
import java.util.*;
import java.util.concurrent.*;
import java.util.regex.*;

public class Solution {
    static void printArr(int[] arr) {
        System.out.print(arr[0]);
        for(int i=1; i < arr.length; i++) {
            System.out.print(" ");
            System.out.print(arr[i]);
        }
        System.out.println();
    }
    // Complete the insertionSort2 function below.
    static void insertionSort2(int n, int[] arr) {
        int ithVal, iNext;
        
        for (int i=1; i < arr.length; i++) {
            ithVal = arr[i];
            
            iNext = i;
            // check left of ithval until smaller encountered
            for (int j=i-1; j > -1; j--) {
                if (arr[j] > ithVal) {
                    arr[j+1] = arr[j];
                    iNext = j;                    
                } else {
                    break;
                }
            }
            
            if (iNext != i) {
                arr[iNext] = ithVal;
            }
            printArr(arr);
        }

    }

    private static final Scanner scanner = new Scanner(System.in);

    public static void main(String[] args) {
        int n = scanner.nextInt();
        scanner.skip("(\r\n|[\n\r\u2028\u2029\u0085])?");

        int[] arr = new int[n];

        String[] arrItems = scanner.nextLine().split(" ");
        scanner.skip("(\r\n|[\n\r\u2028\u2029\u0085])?");

        for (int i = 0; i < n; i++) {
            int arrItem = Integer.parseInt(arrItems[i]);
            arr[i] = arrItem;
        }

        insertionSort2(n, arr);

        scanner.close();
    }
}
