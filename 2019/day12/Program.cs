using System;
using System.Numerics;

namespace day12
{
    class Program
    {
        static void Main(string[] args)
        {
            Vector3[] moonPositions = {
                new Vector3 { x=-14, y=-4, z=-11 },
                new Vector3 { x=-9, y=6, z=-7 },
                new Vector3 { x=4, y=1, z=4 },
                new Vector3 { x=2, y=-14, z=-9 }
            };

            Vector3[] moonVelocities = {
                new Vector3(), new Vector3(), new Vector3(), new Vector3()
            };

            /* Part 1 */
            for(int i = 0; i < 1000; i++)
            {
                // Gravity
                for(int m1 = 0; m1 < 4; m1++)
                {
                    Vector3 vel = moonVelocities[m1];
                    Vector3 pos = moonPositions[m1];
                    for(int m2 = m1 + 1; m2 < 4; m2++)
                    {
                        int mod = Math.Clamp(moonPositions[m2].x - pos.x, -1, 1);
                        vel.x += mod;
                        moonVelocities[m2].x -= mod;

                        mod = Math.Clamp(moonPositions[m2].y - pos.y, -1, 1);
                        vel.y += mod;
                        moonVelocities[m2].y -= mod;

                        mod = Math.Clamp(moonPositions[m2].z - pos.z, -1, 1);
                        vel.z += mod;
                        moonVelocities[m2].z -= mod;
                    }
                }

                // Apply velocity
                for(int m = 0; m < 4; m++)
                    moonPositions[m] += moonVelocities[m];
            }


            // Energy
            int sum = 0;
            for(int m = 0; m < 4; m++)
                sum += moonPositions[m].Energy() * moonVelocities[m].Energy();
            
            Console.WriteLine(sum);

            /* Part 2 */
            moonPositions = new Vector3[] {
                new Vector3 { x=-14, y=-4, z=-11 },
                new Vector3 { x=-9, y=6, z=-7 },
                new Vector3 { x=4, y=1, z=4 },
                new Vector3 { x=2, y=-14, z=-9 }
            };

            // x, y, z
            BigInteger[] repeats = new BigInteger[3];
            for(int dim = 0; dim < 3; dim++)
            {
                (int, int)[] moons = new (int, int)[4];
                for(int i = 0; i < 4; i++)
                {
                    if(dim == 0)
                        moons[i] = (moonPositions[i].x, 0);
                    else if (dim == 1)
                        moons[i] = (moonPositions[i].y, 0);
                    else
                        moons[i] = (moonPositions[i].z, 0);
                }
                (int, int)[] start = new (int, int)[4];
                Array.Copy(moons, start, 4);
                
                for(BigInteger i = 0; true; i++)
                {
                    for(int m1 = 0; m1 < 4; m1++)
                    {
                        int m1x = moons[m1].Item1;
                        for(int m2 = m1 + 1; m2 < 4; m2++)
                        {
                            if(m1x == moons[m2].Item1)
                                continue;
                            int mod = (m1x < moons[m2].Item1) ? 1 : -1;

                            moons[m1].Item2 += mod;
                            moons[m2].Item2 -= mod;
                        }
                    }

                    for(int m = 0; m < 4; m++)
                        moons[m].Item1 += moons[m].Item2;

                    if(Equals(moons, start))
                    {
                        repeats[dim] = i + 1;
                        break;
                    }
                }
            }

            Console.WriteLine(LCM(repeats[0], LCM(repeats[1], repeats[2])));
        }

        static bool Equals((int, int)[] a, (int, int)[] b)
        {
            for(int i = 0; i < 4; i++)
            {
                if(a[i] != b[i])
                    return false;
            }
            return true;
        }

        static BigInteger GCF(BigInteger a, BigInteger b)
        {
            while (b != 0)
            {
                BigInteger temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }

        static BigInteger LCM(BigInteger a, BigInteger b)
        {
            return (a / GCF(a, b)) * b;
        }
    }

    class Vector3
    {
        public int x = 0, y = 0, z = 0;

        public static Vector3 operator+(Vector3 lhs, Vector3 rhs)
        {
            return new Vector3 {
                x = lhs.x + rhs.x,
                y = lhs.y + rhs.y,
                z = lhs.z + rhs.z
            };
        }

        public int Energy() => Math.Abs(x) + Math.Abs(y) + Math.Abs(z);
    }
}
