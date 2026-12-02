increases :: [Int] -> Int -> Int
increases ns d
  = incr' (drop d ns) (take d ns)
  where
    incr' (x:xs) (y:ys) = incr' xs (ys++[x]) + fromEnum (x > y)
    incr' _ _ = 0

main = do
  contents <- readFile "input.txt"
  let tmp = map (read::String->Int) (lines contents)
  print (increases tmp 1)
  print (increases tmp 3)