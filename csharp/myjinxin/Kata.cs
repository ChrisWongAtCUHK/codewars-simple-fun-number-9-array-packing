namespace myjinxin
{
  using System;
  using System.Linq;

  public class Kata
  {
    public int ArrayPacking(int[] a)
    {
      Array.Reverse(a);
      string bits = string.Join("", a.Select(x => To8Bits(x)));

      return ToInt(bits);
    }

    public string To8Bits(int n)
    {
      int[] qs = [128, 64, 32, 16, 8, 4, 2, 1];
      string r = "";

      foreach (int q in qs)
      {
        r += (n / q).ToString();
        n = n % q;
      }

      return r;
    }

    public int ToInt(string bits)
    {
      int x = 0;
      int multiple = 1;
      for (int i = bits.Length - 1; i >= 0; i--)
      {
        x += Convert.ToInt16(bits[i] + "") * multiple;
        multiple *= 2;
      }
      return x;
    }
  }
}