pos :: [(String, String)] -> (Int, Int)
pos [] = (0, 0)
pos ((dir, mag):xs)
  | dir == "forward" = (h + read mag, d)
  | dir == "down"    = (h, d + read mag)
  | dir == "up"      = (h, d - read mag)
  where (h, d) = pos xs

pos' :: [(String, String)] -> (Int, Int, Int)
pos' [] = (0, 0, 0)
pos' ((dir, mag):xs)
  | dir == "forward" = (h + x, d + a * x, a)
  | dir == "down"    = (h, d, a + x)
  | dir == "up"      = (h, d, a - x)
  where
    (h, d, a) = pos' xs
    x = read mag

main = do
  contents <- readFile "input.txt"
  let tmp = [(d, m) | d:m:_ <- map words (lines contents)]
  print (let (h, d) = pos tmp in h * d)
  print (let (h, d, _) = pos' (reverse tmp) in h * d)