public class MyQueue {
    private Stack<int> s1;
    private Stack<int> s2;
    private Stack<int> s3;
    public MyQueue() {
        s1 = new Stack<int>();
        s2 = new Stack<int>();
        s3 = new Stack<int>();
    }
    
    public void Push(int x) {
        int size = s1.Count;
        
        s2.Push(x);
        for(int i = 0; i < size; i++){
            s3.Push(s1.Pop());
        }

        int tempSize = s3.Count;
        for(int i = 0; i < tempSize; i++) {
            s2.Push(s3.Pop());
        }

        var temp = s1;
        s1 = s2;
        s2 = temp;
    }
    
    public int Pop() {
       return s1.Pop();
    }
    
    public int Peek() {
        return s1.Peek();
    }
    
    public bool Empty() {
        if(s1.Count == 0)
            return true; 
        return false;
    }
}

/**
 * Your MyQueue object will be instantiated and called as such:
 * MyQueue obj = new MyQueue();
 * obj.Push(x);
 * int param_2 = obj.Pop();
 * int param_3 = obj.Peek();
 * bool param_4 = obj.Empty();
 */