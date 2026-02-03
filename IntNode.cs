namespace Cây_nhị_phân_tìm_kiếm;
public class IntNode//1.Khởi tạo
{
    public int data;
    public IntNode left;
    public IntNode right;
    public int Data { get { return data; } set { data = value; } } 
    public IntNode Left { get { return left; } set { left = value; } } 
    public IntNode Right { get { return right; } set { right = value; } }
    public IntNode(int x = 0)
    {
        data = x;
        left = null;
        right = null;
    }
    public bool InsertNode(int x)//2.Chèn node có giá trị x vào cây
    {
        if (x == data)//Trùng giá trị
            return false;
        else if (x < data)//Giá trị cần thêm nhỏ hơn -> chèn qua trái
        {
            if (left == null)
                left = new IntNode(x);
            else
                return left.InsertNode(x);
        }
        else//Giá trị cần thêm lớn hơn -> chèn qua phải
        {
            if (right == null)
                right = new IntNode(x);
            else
                return right.InsertNode(x);
        }
        return true;
    }
    public void NLR()
    {
        Console.Write(Data + "; ");
        if (left != null)
            left.NLR();
        if (right != null)
            right.NLR();
    }
    public void LNR()
    {
        if (left != null)
            left.LNR();
        Console.Write(Data + "; ");
        if (right != null)
            right.LNR();
    }
    public void LRN()
    {
        if (left != null)
            left.LRN();
        if (right != null)
            right.LRN();
        Console.Write(Data + "; ");
    }
    public IntNode SearchX(int x)
    {
        if (data == x)
            return this;
        else if (x < data)
        {
            if (left == null)
                return null;
            return left.SearchX(x);
        }
        else
        {
            if (right == null)
                return null;
            return right.SearchX(x);
        }
    }
    public IntNode RightMost()
    {
        if (right == null)
            return this;
        return right.RightMost();
    }
    public IntNode LeftMost()
    {
        if (left == null)
            return this;
        return left.LeftMost();
    }
}