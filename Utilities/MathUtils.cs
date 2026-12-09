using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
namespace AAModClassic.Utilities
{
    public static class MathUtils
    {
        public static bool TryGetLaunchVelocity(Vector2 goal, float initialYVelocity, float gravity, out Vector2 velocity)
        {
            if (MathF.Abs(gravity) == 0)
            {
                velocity = Vector2.Zero;
                return false;
            }

            float vyisq = initialYVelocity * initialYVelocity;

            float d = vyisq + 2 * gravity * goal.Y;

            if (d < 0)
            {
                velocity = Vector2.Zero;
                return false;
            }

            float vyf = -MathF.Sqrt(d);
            float t = Math.Abs((vyf - initialYVelocity) / gravity);

            if (t <= float.Epsilon)
            {
                velocity = Vector2.Zero;
                return false;
            }

            float vxi = goal.X / t;

            if (float.IsNaN(vxi) || float.IsInfinity(vxi))
            {
                velocity = Vector2.Zero;
                return false;
            }

            velocity = new Vector2(vxi, -initialYVelocity);
            return true;
        }

        public static bool TryGetLaunchSpeed(Vector2 start, Vector2 goal, Vector2 launchDirection, float gravity, out float speed, float minLiftRadians = 0.1f)
        {
            speed = 0f;

            if (gravity <= 0f || launchDirection.LengthSquared() < 1e-8f || minLiftRadians < 0f)
                return false;

            Vector2 delta = goal - start;
            const float epsilon = 1e-5f;

            if (delta.LengthSquared() < epsilon * epsilon)
            {
                speed = 0f;
                return true;
            }

            Vector2 dir = Vector2.Normalize(launchDirection);

            float goalElevation = MathF.Atan2(delta.Y, MathF.Abs(delta.X));
            float dirElevation = MathF.Atan2(dir.Y, MathF.Abs(dir.X));

            float liftAboveGoal = goalElevation - dirElevation;

            if (liftAboveGoal < minLiftRadians)
            {
                float targetElevation = goalElevation - minLiftRadians;

                float maxUpwardElevation = -MathF.PI * 0.45f;
                targetElevation = MathF.Max(targetElevation, maxUpwardElevation);

                float horizSign = MathF.Abs(delta.X) > epsilon ? MathF.Sign(delta.X) : (MathF.Abs(dir.X) > epsilon ? MathF.Sign(dir.X) : 1f);

                float cosE = MathF.Cos(targetElevation);
                float sinE = MathF.Sin(targetElevation);
                dir = new Vector2(horizSign * cosE, sinE);
            }

            if (MathF.Abs(dir.X) < epsilon)
            {
                if (MathF.Abs(delta.X) > epsilon || dir.Y <= epsilon || delta.Y <= 0f)
                    return false;

                speed = MathF.Sqrt(2f * gravity * delta.Y) / dir.Y;
                return float.IsFinite(speed) && speed > 0f;
            }

            if (MathF.Sign(delta.X) != MathF.Sign(dir.X))
                return false;

            float cross = delta.X * dir.Y - delta.Y * dir.X;

            float denominator = 2f * dir.X * cross;

            if (MathF.Abs(denominator) < 1e-8f)
                return false;

            float speedSquared = (-gravity * delta.X * delta.X) / denominator;

            if (speedSquared <= 0f)
                return false;

            speed = MathF.Sqrt(speedSquared);
            return float.IsFinite(speed) && speed > 0f;
        }

        public static float CircInEasing(float amount) => (1f - (float)Math.Sqrt(1 - Math.Pow(amount, 2f)));
        public static float CircOutEasing(float amount) => (float)Math.Sqrt(1 - Math.Pow(amount - 1f, 2f));
        public static float CircInOutEasing(float amount) => amount < 0.5 ? (1f - (float)Math.Sqrt(1 - Math.Pow(2 * amount, 2f))) / 2f : ((float)Math.Sqrt(1 - Math.Pow(-2f * amount - 2f, 2f)) + 1f) / 2f;

        public static float ExpInEasing(float amount)
        {
            if (amount != 0f)
            {
                return (float)Math.Pow(2.0, 10f * amount - 10f);
            }

            return 0f;
        }
        public static float ExpOutEasing(float amount)
        {
            if (amount != 1f)
            {
                return 1f - (float)Math.Pow(2.0, -10f * amount);
            }

            return 1f;
        }

        public static float SineInEasing(float amount) => 1f - (float)Math.Cos(amount * MathF.PI / 2f);
        public static float SineOutEasing(float amount) => (float)Math.Sin(amount * MathF.PI / 2f);
        public static float SineInOutEasing(float amount) => (0f - ((float)Math.Cos(amount * MathF.PI) - 1f)) / 2f;
        public static float SineBumpEasing(float amount) => (float)Math.Sin(amount * MathF.PI);

        public static float PolyInEasing(float amount, float degree) => (float)Math.Pow(amount, degree);
        public static float PolyOutEasing(float amount, float degree) => 1f - (float)Math.Pow(1f - amount, degree);
        public static float PolyInOutEasing(float amount, float degree) => amount < 0.5f ? (float)Math.Pow(2, degree - 1) * (float)Math.Pow(amount, degree) : 1f - (float)Math.Pow(-2 * amount + 2, degree) / 2f;

        public static Vector2 ClampMagnitude(this Vector2 v, float min, float max)
        {
            return v.SafeNormalize(Vector2.UnitY) * MathHelper.Clamp(v.Length(), min, max);
        }
    }

    public class BezierCurve(params Vector2[] controls)
    {
        public Vector2[] ControlPoints = controls;

        public Vector2 Evaluate(float interpolant) => PrivateEvaluate(ControlPoints, MathHelper.Clamp(interpolant, 0f, 1f));

        public List<Vector2> GetPoints(int totalPoints)
        {
            float perStep = 1f / totalPoints;

            List<Vector2> points = [];

            for (float step = 0f; step <= 1f; step += perStep)
                points.Add(Evaluate(step));

            return points;
        }

        private static Vector2 PrivateEvaluate(Vector2[] points, float T)
        {
            while (points.Length > 2)
            {
                Vector2[] nextPoints = new Vector2[points.Length - 1];
                for (int k = 0; k < points.Length - 1; k++)
                    nextPoints[k] = Vector2.Lerp(points[k], points[k + 1], T);

                points = nextPoints;
            }

            if (points.Length <= 1)
                return Vector2.Zero;

            return Vector2.Lerp(points[0], points[1], T);
        }
    }
}
