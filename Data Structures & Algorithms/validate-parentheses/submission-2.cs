public class Solution {
    public bool IsValid(string s) {
        Stack<char> openBrackets = new Stack<char>();

        for(int i = 0; i < s.Length; i++){
            if(s[i] == '(' || s[i] == '[' || s[i] == '{')
                openBrackets.Push(s[i]);
            else {
                if(openBrackets.Count != 0) {
                    char top = openBrackets.Pop();
                    if(s[i] == ')' && top != '(' ||
                       s[i] == ']' && top != '[' ||
                       s[i] == '}' && top != '{') {
                            return false;
                    } 
                }
                else {
                    return false;
                }
            }
        }

        return openBrackets.Count == 0;
    }
}