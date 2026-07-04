package com.walletapp.ui.screens

import androidx.compose.foundation.layout.*
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.verticalScroll
import androidx.compose.material.icons.Icons
import androidx.compose.material.icons.filled.ArrowBack
import androidx.compose.material3.*
import androidx.compose.runtime.*
import androidx.compose.ui.Modifier
import androidx.compose.ui.unit.dp
import androidx.hilt.navigation.compose.hiltViewModel
import androidx.navigation.NavController
import com.walletapp.data.models.LoyaltyCard
import com.walletapp.viewmodel.CardViewModel
import java.util.*

@Composable
fun AddCardScreen(
    navController: NavController,
    viewModel: CardViewModel = hiltViewModel()
) {
    var cardName by remember { mutableStateOf("") }
    var cardNumber by remember { mutableStateOf("") }
    var brand by remember { mutableStateOf("") }
    var points by remember { mutableStateOf("0") }
    var isLoading by remember { mutableStateOf(false) }

    Scaffold(
        topBar = {
            TopAppBar(
                title = { Text("Add Loyalty Card") },
                navigationIcon = {
                    IconButton(onClick = { navController.popBackStack() }) {
                        Icon(Icons.Filled.ArrowBack, contentDescription = "Back")
                    }
                },
                colors = TopAppBarDefaults.topAppBarColors(
                    containerColor = MaterialTheme.colorScheme.primary,
                    titleContentColor = MaterialTheme.colorScheme.onPrimary
                )
            )
        }
    ) { paddingValues ->
        Column(
            modifier = Modifier
                .padding(paddingValues)
                .verticalScroll(rememberScrollState())
                .fillMaxSize()
                .padding(16.dp),
            verticalArrangement = Arrangement.spacedBy(16.dp)
        ) {
            OutlinedTextField(
                value = cardName,
                onValueChange = { cardName = it },
                label = { Text("Card Name") },
                modifier = Modifier.fillMaxWidth(),
                placeholder = { Text("e.g., Coffee Shop") }
            )

            OutlinedTextField(
                value = cardNumber,
                onValueChange = { cardNumber = it },
                label = { Text("Card Number") },
                modifier = Modifier.fillMaxWidth(),
                placeholder = { Text("Enter card number") }
            )

            OutlinedTextField(
                value = brand,
                onValueChange = { brand = it },
                label = { Text("Brand") },
                modifier = Modifier.fillMaxWidth(),
                placeholder = { Text("e.g., Starbucks") }
            )

            OutlinedTextField(
                value = points,
                onValueChange = { points = it },
                label = { Text("Initial Points") },
                modifier = Modifier.fillMaxWidth(),
                placeholder = { Text("0") }
            )

            Spacer(modifier = Modifier.height(16.dp))

            Button(
                onClick = {
                    if (cardName.isNotBlank() && cardNumber.isNotBlank()) {
                        isLoading = true
                        val newCard = LoyaltyCard(
                            id = UUID.randomUUID().toString(),
                            name = cardName,
                            cardNumber = cardNumber,
                            brand = brand,
                            points = points.toIntOrNull() ?: 0,
                            createdAt = System.currentTimeMillis()
                        )
                        viewModel.addCard(newCard)
                        navController.popBackStack()
                    }
                },
                modifier = Modifier
                    .fillMaxWidth()
                    .height(50.dp),
                enabled = !isLoading && cardName.isNotBlank() && cardNumber.isNotBlank()
            ) {
                if (isLoading) {
                    CircularProgressIndicator(modifier = Modifier.size(20.dp))
                } else {
                    Text("Add Card")
                }
            }
        }
    }
}
