public class Solution {
    public int MaximumWealth(int[][] accounts) {
        int work = 0;
        int richest =0;
        for(int i=0; i<accounts.Length; i++){
            work =0;
            for(int j =0; j<accounts[i].Length;j++){
                work+=accounts[i][j];
            }
            if(work>richest){
                richest = work ;
            }
        }
        return richest;
    }
}