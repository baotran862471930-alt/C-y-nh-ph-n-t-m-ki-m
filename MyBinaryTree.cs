namespace Cây_nhị_phân_tìm_kiếm;
public class MyBinaryTree
{
    private IntNode root;
    public IntNode Root { get { return root; } set { root = value; } }
    public MyBinaryTree()
    {
        Root = null;
    }
    public bool Insert(int x)
    {
        if (Root == null)
        {
            Root = new IntNode(x);
            return true;
        }
        return Root.InsertNode(x);
    }
    public void Input()
    {
        do
        {
            int x;
            Console.Write("Nhập nút gốc của cây (trùng kết thúc): ");
            int.TryParse(Console.ReadLine(),out x);
            if (Insert(x) == true)
                Console.WriteLine("Nút gốc đã được thêm thành công!");
            else
            {
                Console.WriteLine("Nút gốc đã tồn tại, vui lòng nhập lại!");
                return;
            }
        } while (true);
    }
    public void PreOrder()
    {
        if (root == null)
            return;
        root.NLR();
    }
    public void InOrder()
    {
        if (root == null)
            return;
        root.LNR();
    }
    public void PostOrder()
    {
        if (root == null)
            return;
        root.LRN();
    }
    public IntNode SearchNode(int x)
    {
        if (root == null)
            return null;
        return root.SearchX(x);
    }
    public IntNode FindMax()
    {
        if (root == null)
            return null;
        return root.RightMost();
    }
    public IntNode FindMin()
    {
        if (root == null)
            return null;
        return root.LeftMost();
    }
    public void IntNodeLe(IntNode node)//In các nút có giá trị lẻ
    {
        if (node == null)
            return;
        if (node.Data % 2 != 0)
            Console.Write(node.Data + "; ");
        IntNodeLe(node.Left);
        IntNodeLe(node.Right);
    }
    public IntNode TimNodeMax()
    {
        if (Root == null)
            return null;
        IntNode current = Root;
        while (current.Right != null)
            current = current.Right;
        return current;
    }
    public IntNode TimNodeNhoNhatCuaCayConPhai(IntNode node)
    {
        if (node == null || node.Right == null)
            return null;
        IntNode current = node.Right;// Duyệt về phía cây con bên trái của con phải
        while (current.Left != null)
            current = current.Left;
        return current;
    }
    public int DoCaoCuaCay(IntNode node)//Độ cao của cây
    {
        if (node == null)
            return 0;
        int leftHeight = DoCaoCuaCay(node.Left);
        int rightHeight = DoCaoCuaCay(node.Right);
        return Math.Max(leftHeight, rightHeight) + 1;
    }
    public int DemSoNut(IntNode node)//Đếm số nút trong cây
    {
        if (node == null)
            return 0;
        return 1 + DemSoNut(node.Left) + DemSoNut(node.Right);
    }
    public int TinhTongCacNut(IntNode node)//Tính tổng các nút trong cây
    {
        if (node == null)
            return 0;
        return node.Data + TinhTongCacNut(node.Left) + TinhTongCacNut(node.Right);
    }
    public int DemSoNutLa(IntNode node)//Đếm số nút lá (nút bậc 0)
    {
        if (node == null)
            return 0;
        if (node.Left == null && node.Right == null)
            return 1;
        return DemSoNutLa(node.Left) + DemSoNutLa(node.Right);
    }
    public int TinhTongCacNutLa(IntNode node)//Tính tổng các nút lá
    {
        if (node == null)
            return 0;
        if (node.Left == null && node.Right == null)
            return node.Data;
        return TinhTongCacNutLa(node.Left) + TinhTongCacNutLa(node.Right);
    }
    public int DemSoNutCoMotCon(IntNode node)//Đếm số nút có một con(node bậc 1)
    {
        if (node == null)
            return 0;
        int count = 0;
        if ((node.Left == null) ^ (node.Right == null)) // Kiểm tra nếu chỉ có một con
            count = 1;
        return count + DemSoNutCoMotCon(node.Left) + DemSoNutCoMotCon(node.Right);
    }
    public int DemSoNutCoMotCayConPhai(IntNode node)//Đếm số nút có 1 con phải
    {
        if (node == null)
            return 0;
        int count = 0;
        if (node.Left != null && node.Right != null) // Kiểm tra nếu có 1 con trái
            count = 1;
        return count + DemSoNutCoMotCayConPhai(node.Left) + DemSoNutCoMotCayConPhai(node.Right);
    }
    public int DemSoNutCoMotCayConTrai(IntNode node)//Đếm số nút có hai con
    {
        if (node == null)
            return 0;
        int count = 0;
        if (node.Left != null && node.Right != null) // Kiểm tra nếu có hai con
            count = 1;
        return count + DemSoNutCoMotCayConTrai(node.Left) + DemSoNutCoMotCayConTrai(node.Right);
    }
    public int DemSoNutCoHaiCon(IntNode node)//Đếm số nút có hai con(node bậc 2)
    {
        if (node == null)
            return 0;
        int count = 0;
        if (node.Left != null && node.Right != null) // Kiểm tra nếu chỉ có hai con
            count = 1;
        return count + DemSoNutCoHaiCon(node.Left) + DemSoNutCoHaiCon(node.Right);
    }
    public int DoDaiDuongDiTuGocDenX(IntNode node, int x)//Độ dài đường đi từ gốc đến nút có giá trị x
    {
        if (node == null)
            return -1; // Trả về -1 nếu không tìm thấy nút
        if (node.Data == x)
            return 0; // Độ dài từ nút đến chính nó là 0
        int leftLength = DoDaiDuongDiTuGocDenX(node.Left, x);
        if (leftLength != -1)
            return leftLength + 1; // Nút nằm trong cây con bên trái
        int rightLength = DoDaiDuongDiTuGocDenX(node.Right, x);
        if (rightLength != -1)
            return rightLength + 1; // Nút nằm trong cây con bên phải
        return -1; // Nút không tồn tại trong cây
    }
}