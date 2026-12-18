

public class Calculator : AdvancedArithmetic
{
    public int divisorSum(int n)
    {
        int half = n/2;
        int sum = 0;
        for (int i=1; i <= n; i++) {
            if ((n%i) == 0) {
                sum += i;
            }
        }
        
        return sum;
    }
}

