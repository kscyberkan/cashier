-- CreateEnum
CREATE TYPE "OrderStatus" AS ENUM ('pending', 'served', 'cancel');

-- AlterTable
ALTER TABLE "MenuItem" ALTER COLUMN "detail" DROP DEFAULT;

-- AlterTable
ALTER TABLE "Order" ADD COLUMN     "status" "OrderStatus" NOT NULL DEFAULT 'pending';
