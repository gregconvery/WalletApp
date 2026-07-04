package com.walletapp.data.repository

import com.walletapp.data.db.LoyaltyCardDao
import com.walletapp.data.models.LoyaltyCard
import kotlinx.coroutines.flow.Flow
import javax.inject.Inject

class CardRepository @Inject constructor(
    private val cardDao: LoyaltyCardDao
) {
    fun getAllCards(): Flow<List<LoyaltyCard>> = cardDao.getAllCards()

    fun getCardById(id: String): Flow<LoyaltyCard?> = cardDao.getCardById(id)

    suspend fun addCard(card: LoyaltyCard) = cardDao.insertCard(card)

    suspend fun updateCard(card: LoyaltyCard) = cardDao.updateCard(card)

    suspend fun deleteCard(card: LoyaltyCard) = cardDao.deleteCard(card)

    suspend fun getCardByNumber(cardNumber: String): LoyaltyCard? =
        cardDao.getCardByNumber(cardNumber)
}
