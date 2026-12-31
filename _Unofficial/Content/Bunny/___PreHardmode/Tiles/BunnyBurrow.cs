using AAModClassic._Content._Misc.__Hardmode.Items.Consumables;
using Terraria.ID;
using Terraria.ModLoader;

namespace AAModClassic._Unofficial.Content.Bunny.___PreHardmode.Tiles
{
    public class BunnyBurrow : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<BunnyBurrow_Tile>());
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.Bunny);
            recipe.AddIngredient(ModContent.ItemType<Carrot>(), 3);
            recipe.AddIngredient(ItemID.DirtBlock, 50);
            recipe.Register();
        }
    }
}
