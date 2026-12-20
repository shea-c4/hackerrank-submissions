

	// Add your code here
    public Difference(int[] e) {
        this.elements = e;
    }
    
    public void computeDifference() {
        int[] temp = new int[this.elements.Length];
        Array.Copy(this.elements, temp, this.elements.Length);
        Array.Sort(temp);
        
        this.maximumDifference = temp.Last() - temp.First();
    }
