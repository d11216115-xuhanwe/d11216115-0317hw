using System;

public class Test
{
    
    public int Mid;
    public int Final;

    
    public Test()
    {
    }

    public double GetAvg()
    {
        return (Mid + Final) / 2.0;
    }

    public void SetGrade(int m, int f)
    {
        Mid = m;
        Final = f;
    }
}