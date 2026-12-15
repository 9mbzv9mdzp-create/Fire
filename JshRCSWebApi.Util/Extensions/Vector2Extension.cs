using System.Numerics;

namespace JshRCSWebApi.Util.Extensions
{
    public static class Vector2Extension
    {
        public static Vector2 MoveTowards(this Vector2 current, Vector2 target, float maxDistanceDelta)
        {
            float num = target.X - current.X;
            float num2 = target.Y - current.Y;
            float num3 = num * num + num2 * num2;
            if (num3 == 0f || (maxDistanceDelta >= 0f && num3 <= maxDistanceDelta * maxDistanceDelta))
            {
                return target;
            }

            float num4 = (float)Math.Sqrt(num3);
            return new Vector2(current.X + num / num4 * maxDistanceDelta, current.Y + num2 / num4 * maxDistanceDelta);
        }
    }
}
