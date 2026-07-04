package com.walletapp.data.models

import androidx.room.Entity
import androidx.room.PrimaryKey

@Entity(tableName = "loyalty_cards")
data class LoyaltyCard(
    @PrimaryKey
    val id: String,
    val name: String,
    val cardNumber: String,
    val brand: String,
    val points: Int = 0,
    val balance: Double = 0.0,
    val createdAt: Long = System.currentTimeMillis(),
    val lastUsed: Long = 0,
    val expiryDate: String? = null,
    val notes: String? = null
)
