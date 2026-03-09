using Unity.VisualScripting;

namespace E_GridTable
{
    public struct TetrominoDataBase
    {
        public static TetrominoData creatT()
        {
            return new TetrominoData
            {
                type = E_TetrominoType.T,
                shape = new bool[4, 4, 4]
                {
                    {
                        { false, true,  false, false },
                        { true,  true,  true,  false },
                        { false, false, false, false },
                        { false, false, false, false },
                    },
                    {
                        { false, true,  false, false },
                        { false, true,  true,  false },
                        { false, true,  false, false },
                        { false, false, false, false },
                    },
                    {
                        { true,  true,  true, false },
                        { false,  true, false,  false },
                        { false, false,  false, false },
                        { false, false, false, false },
                    },
                    {
                        { false, true,  false, false },
                        { true,  true,  false, false },
                        { false, true,  false, false },
                        { false, false, false, false },
                    }
                }
            };
        }
        public static TetrominoData creatI()
        {
            TetrominoData data = new TetrominoData();
            data.type = E_TetrominoType.I;
            data.shape = new bool[4, 4, 4]
            {
                {
                    { false, false, true,  false },
                    { false, false, true,  false },
                    { false, false, true,  false },
                    { false, false, true,  false },
                },

// rotation 1 水平
                {
                    { false, false, false, false },
                    { false, false, false, false },
                    { true ,  true ,  true ,  true  },
                    { false, false, false, false },
                },
                {
                    { false, false, true,  false },
                    { false, false, true,  false },
                    { false, false, true,  false },
                    { false, false, true,  false },
                },

// rotation 1 水平
                {
                    { false, false, false, false },
                    { false, false, false, false },
                    { true ,  true ,  true ,  true  },
                    { false, false, false, false },
                },
            };
            return data;
        }
        public static TetrominoData creatO()
        {
            TetrominoData data = new TetrominoData();
            data.type = E_TetrominoType.O;
            data.shape = new bool[4, 4, 4];
            for (int i = 0; i < 4; i++)
            {
                data.shape[i, 1, 1] = true;
                data.shape[i, 1, 2] = true;
                data.shape[i, 2, 1] = true;
                data.shape[i, 2, 2] = true;
            }

            return data;
        }
        public static TetrominoData creatS()
        {
          return new TetrominoData()
          {
              type = E_TetrominoType.S,
              shape = new bool[4, 4, 4]
              {
                  {
                      { false, true,  false, false },
                      { false, true,  true,  false },
                      { false, false, true, false },
                      { false, false, false, false },
                  },
                  {
                      { false, false, false, false },
                      { false, true , true,  false },
                      { true , true , false, false },
                      { false, false, false, false },
                  },
                  {
                      { false, true,  false, false },
                      { false, true,  true,  false },
                      { false, false, true, false },
                      { false, false, false, false },
                  },
                  {
                      { false, false, false, false },
                      { false, true , true,  false },
                      { true , true , false, false },
                      { false, false, false, false },
                  },
              }
          };  
        }
        public static TetrominoData creatZ()
        {
            return new TetrominoData()
            {
                type = E_TetrominoType.Z,
                shape = new bool[4, 4, 4]
                {
                    {
                        { false, false,  true, false },
                        { false, true ,  true,  false },
                        { false, true , false, false },
                        { false, false, false, false },
                    },
                    {
                        { false, false, false, false },
                        { false, true , true , false },
                        { false, false, true , true  },
                        { false, false, false, false },
                    },
                    {
                        { false, false,  true, false },
                        { false, true ,  true,  false },
                        { false, true , false, false },
                        { false, false, false, false },
                    },
                    {
                        { false, false, false, false },
                        { false, true , true , false },
                        { false, false, true , true  },
                        { false, false, false, false },
                    },
                }
            };  
        }
        public static TetrominoData creatJ()
        {
            return new TetrominoData()
            {
                type = E_TetrominoType.J,
                shape = new bool[4, 4, 4]
                {
                    {
                        { false, true,  false, false },
                        { false, true,  false, false },
                        { true,  true,  false, false },
                        { false , false ,  false, false },
                    },
                    {
                        { false, false, false, false },
                        { true , false, false, false },
                        { true , true , true , false  },
                        { false, false, false, false },
                    },
                    {
                        { false, true,  true, false },
                        { false, true,  false, false },
                        { false, true,  false, false },
                        { false, false,  false, false },
                    },
                    {
                        { false, false, false, false },
                        { false, false, false, false },
                        { false , true , true , true  },
                        { false, false, false, true  },
                    },
                }
            };  
        }
        public static TetrominoData creatL()
        {
            return new TetrominoData()
            {
                type = E_TetrominoType.L,
                shape = new bool[4, 4, 4]
                {
                    {
                        { false, true,  false, false },
                        { false, true,  false, false },
                        { false, true,  true, false },
                        { false, false,  false, false },
                    },
                    {
                        { false, false, false, false },
                        { false, false, false, true },
                        { false , true , true , true  },
                        { false, false, false, false },
                    },
                    {
                        { true , true,  false, false },
                        { false, true,  false, false },
                        { false, true,  false, false },
                        { false, false,  false, false },
                    },
                    {
                        { false, false, false, false },
                        { false, false, false, false },
                        { true , true , true , false  },
                        { true , false, false, false },
                    },
                }
            };  
        }
    }
}