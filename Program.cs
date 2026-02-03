namespace Cây_nhị_phân_tìm_kiếm;

class Program
{
    static void Main(string[] args)
    {
        MyBinaryTree tree = new MyBinaryTree();
        tree.Input();
        Console.WriteLine("\n------Duyệt cây theo NLR: ");
        tree.PreOrder();
        Console.WriteLine("\n------Duyệt cây theo LNR: ");
        tree.InOrder();
        Console.WriteLine("\n------Duyệt cây theo LRN: ");
        tree.PostOrder();
        Console.Write("Nhập giá trị cần tìm: ");
        int x=int.Parse(Console.ReadLine());
        IntNode result = tree.SearchNode(x);
        if (result != null)
            Console.WriteLine("Tìm thấy nút với giá trị: " + result.Data);
        else
            Console.WriteLine("Không tìm thấy nút với giá trị: " + x);
        IntNode max = tree.FindMax();
        Console.WriteLine("Nút có giá trị lớn nhất trong cây là: " + max.Data);
        IntNode min = tree.FindMin();
        Console.WriteLine("Nút có giá trị nhỏ nhất trong cây là: " + min.Data);

        Console.WriteLine("Các nút có giá trị lẻ trong cây là: ");
        tree.IntNodeLe(tree.Root);
        Console.WriteLine($"\n\nĐộ cao của cây: {tree.DoCaoCuaCay(tree.Root)}");
        Console.WriteLine($"Số nút trong cây: {tree.DemSoNut(tree.Root)}");
        Console.WriteLine($"Tổng giá trị các nút: {tree.TinhTongCacNut(tree.Root)}");
        Console.WriteLine($"Số nút lá: {tree.DemSoNutLa(tree.Root)}");
        Console.WriteLine($"Tổng giá trị các nút lá: {tree.TinhTongCacNutLa(tree.Root)}");
        Console.WriteLine($"Số nút có 1 con: {tree.DemSoNutCoMotCon(tree.Root)}");
        Console.WriteLine($"Số nút có 2 con: {tree.DemSoNutCoHaiCon(tree.Root)}");

        Console.Write("\nNhập giá trị để tính độ dài đường đi từ gốc đến nút đó: ");
        int findX = int.Parse(Console.ReadLine());
        int pathLength = tree.DoDaiDuongDiTuGocDenX(tree.Root, findX);
        if (pathLength != -1)
            Console.WriteLine($"Độ dài đường đi đến nút {findX} là: {pathLength}");
        else
            Console.WriteLine($"Không tìm thấy nút {findX} trong cây.");

        Console.WriteLine("\n--- Kết thúc chương trình ---");
    }
}
