package com.walletapp.ui.navigation

import androidx.compose.runtime.Composable
import androidx.navigation.compose.NavHost
import androidx.navigation.compose.composable
import androidx.navigation.compose.rememberNavController
import com.walletapp.ui.screens.HomeScreen
import com.walletapp.ui.screens.AddCardScreen
import com.walletapp.ui.screens.CardDetailScreen
import com.walletapp.ui.screens.ScanScreen

@Composable
fun NavGraph() {
    val navController = rememberNavController()

    NavHost(
        navController = navController,
        startDestination = "home"
    ) {
        composable("home") {
            HomeScreen(navController)
        }
        composable("add_card") {
            AddCardScreen(navController)
        }
        composable("scan") {
            ScanScreen(navController)
        }
        composable("card_detail/{cardId}") { backStackEntry ->
            val cardId = backStackEntry.arguments?.getString("cardId") ?: ""
            CardDetailScreen(navController, cardId)
        }
    }
}
